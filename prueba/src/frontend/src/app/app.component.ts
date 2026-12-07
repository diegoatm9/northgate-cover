import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { finalize } from 'rxjs';
import { ApiService } from './api.service';
import { ApiProblem, BusinessType, Policy, PolicyHistory, Quote, PageResult } from './models';

@Component({
 selector:'app-root', standalone:true, imports:[CommonModule,FormsModule,CurrencyPipe,DatePipe],
 templateUrl:'./app.component.html'
})
export class AppComponent {
 private api=inject(ApiService);
 private cdr=inject(ChangeDetectorRef);
 active='quotes'; busy=false; busyLabel='Working on your request'; error=''; success='';
  apiConnected: boolean | null = null;
  private activeRequests = 0;
 businessTypes:BusinessType[]=['Office','RetailShop','Restaurant','Workshop'];
 quoteForm={businessName:'',businessType:'Office' as BusinessType,insuredValue:120000,startDate:this.today()};
 quote?:Quote; reviewReason='Reviewed supporting business information'; policyResult?:Policy;
 policies:Policy[]=[]; page=1; pageSize=8; totalPages=0; totalItems=0; search=''; status='All';
 selected?:Policy; historyData?:PolicyHistory;
 endorsement={newInsuredValue:150000,effectiveDate:this.today(),reason:'Customer updated insured contents value'};
 cancellation={effectiveDate:this.today(),reason:'Customer requested policy cancellation'};
 ngOnInit(){this.loadPolicies();}
 today(){return new Date().toISOString().slice(0,10);}
 nav(v:string){this.active=v;this.error='';this.success='';}
 run<T>(work:()=>import('rxjs').Observable<T>,done:(value:T)=>void){
  this.activeRequests++;
  this.busy=true;
  this.busyLabel='Connecting to Northgate API';
  this.error='';
  work().pipe(finalize(()=>{
   this.activeRequests=Math.max(0,this.activeRequests-1);
   this.busy=this.activeRequests>0;
   this.cdr.markForCheck();
  })).subscribe({
   next:v=>{
    this.apiConnected=true;
    done(v);
    // Angular 21 can run zoneless. Plain component fields changed from an
    // HttpClient subscription do not necessarily schedule a view refresh.
    this.cdr.markForCheck();
   },
   error:e=>{
    this.apiConnected=false;
    this.success='';
    this.error=this.message(e);
    this.cdr.markForCheck();
   }
  });
 }
 message(e:HttpErrorResponse):string{
  const p=(e.error||{}) as ApiProblem;
  const fields=p.errors?Object.entries(p.errors).map(([k,v])=>`${k}: ${v.join(', ')}`).join(' · '):'';
  return [p.detail||p.title||e.message,p.code?`Code: ${p.code}`:'',fields,p.traceId?`Trace: ${p.traceId}`:''].filter(Boolean).join(' — ');
 }
 createQuote(){this.run(()=>this.api.createQuote({...this.quoteForm,insuredValue:Number(this.quoteForm.insuredValue)}),q=>{this.quote=q;this.success='Quote created successfully.';});}
 review(approved:boolean){if(!this.quote)return;this.run(()=>this.api.reviewQuote(this.quote!.id,approved,this.reviewReason),q=>{this.quote=q;this.success=`Quote ${approved?'approved':'rejected'}.`;});}
 issue(){
  if(!this.quote || this.quote.status!=='Approved' || this.busy)return;
  const quoteId=this.quote.id;
  this.run(()=>this.api.issueQuote(quoteId),p=>{
   this.policyResult=p;
   this.quote={...this.quote!,status:'Issued',issuedPolicyId:p.id};
   this.success='Policy issued successfully. The policy register has been updated.';
   this.active='policies';
   this.page=1;
   // Track the refresh as part of the same loading lifecycle. This keeps
   // the UI busy until the newly issued policy is visible in the register.
   this.loadPolicies();
  });
 }
 loadPolicies(){this.run(()=>this.api.searchPolicies(this.search,this.status,this.page,this.pageSize),r=>{this.policies=r.items;this.totalPages=r.totalPages;this.totalItems=r.totalItems;});}
 searchNow(){this.page=1;this.loadPolicies();}
 changePage(n:number){if(n<1||n>this.totalPages)return;this.page=n;this.loadPolicies();}
 openPolicy(p:Policy){this.selected=p;this.active='detail';this.historyData=undefined;this.run(()=>this.api.history(p.id),h=>this.historyData=h);}
 submitEndorsement(){if(!this.selected)return;this.run(()=>this.api.endorse(this.selected!.id,{...this.endorsement,newInsuredValue:Number(this.endorsement.newInsuredValue)}),()=>{this.success='Endorsement recorded.';this.refreshSelected();});}
 submitCancellation(){if(!this.selected)return;this.run(()=>this.api.cancel(this.selected!.id,this.cancellation),()=>{this.success='Policy cancelled and refund recorded.';this.refreshSelected();});}
 refreshSelected(){if(!this.selected)return;this.run(()=>this.api.getPolicy(this.selected!.id),p=>{this.selected=p;this.loadHistory();this.loadPolicies();});}
 loadHistory(){if(this.selected)this.run(()=>this.api.history(this.selected!.id),h=>this.historyData=h);}
 money(v:number){return new Intl.NumberFormat('en-IE',{style:'currency',currency:'EUR'}).format(v);}
 statusClass(s:string){return s.toLowerCase().replace(' ','-');}
}
