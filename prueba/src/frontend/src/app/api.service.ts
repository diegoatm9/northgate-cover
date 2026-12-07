import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Quote, Policy, PolicyHistory, PageResult } from './models';
@Injectable({providedIn:'root'})
export class ApiService {
 private http=inject(HttpClient); private root='/api';
 createQuote(body:unknown):Observable<Quote>{return this.http.post<Quote>(`${this.root}/quotes`,body);}
 reviewQuote(id:string,approved:boolean,reason:string):Observable<Quote>{return this.http.post<Quote>(`${this.root}/quotes/${id}/review`,{approved,reason});}
 issueQuote(id:string):Observable<Policy>{return this.http.post<Policy>(`${this.root}/quotes/${id}/issue`,{});}
 searchPolicies(search:string,status:string,page:number,pageSize=8):Observable<PageResult<Policy>>{
  let p=new HttpParams().set('page',page).set('pageSize',pageSize);
  if(search.trim())p=p.set('search',search.trim()); if(status!=='All')p=p.set('status',status);
  return this.http.get<PageResult<Policy>>(`${this.root}/policies`,{params:p});
 }
 getPolicy(id:string):Observable<Policy>{return this.http.get<Policy>(`${this.root}/policies/${id}`);}
 history(id:string):Observable<PolicyHistory>{return this.http.get<PolicyHistory>(`${this.root}/policies/${id}/history`);}
 endorse(id:string,body:unknown):Observable<unknown>{return this.http.post(`${this.root}/policies/${id}/endorsements`,body);}
 cancel(id:string,body:unknown):Observable<unknown>{return this.http.post(`${this.root}/policies/${id}/cancellation`,body);}
}
