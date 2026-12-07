export type BusinessType = 'Office' | 'RetailShop' | 'Restaurant' | 'Workshop';
export type QuoteStatus = 'PendingReview' | 'Approved' | 'Rejected' | 'Issued' | 'Expired';
export type PolicyStatus = 'Active' | 'Cancelled' | 'Expired';
export interface Quote {
 id:string; quoteNumber:string; businessName:string; businessType:BusinessType; insuredValue:number;
 startDate:string; annualPremium:number; createdAt:string; expiresOn:string; status:QuoteStatus;
 requiresReview:boolean; reviewReason?:string; issuedPolicyId?:string;
}
export interface Policy {
 id:string; policyNumber:string; quoteId:string; businessName:string; businessType:BusinessType;
 insuredValue:number; annualPremium:number; startDate:string; endDate:string; status:PolicyStatus; currentVersion:number;
}
export interface PolicyVersion {
 id:string; policyId:string; versionNumber:number; effectiveDate:string; insuredValue:number;
 annualPremium:number; status:PolicyStatus; reason:string; actor:string; createdAt:string;
}
export interface PremiumMovement {
 id:string; policyId:string; type:'Issue'|'Endorsement'|'Cancellation'; effectiveDate:string;
 amount:number; reason:string; actor:string; createdAt:string;
}
export interface PolicyHistory { currentAnnualPremium:number; versions:PolicyVersion[]; premiumMovements:PremiumMovement[]; }
export interface PageResult<T> { items:T[]; page:number; pageSize:number; totalItems:number; totalPages:number; }
export interface ApiProblem { title?:string; detail?:string; code?:string; traceId?:string; errors?:Record<string,string[]>; }
