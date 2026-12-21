import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Claim {
  id: number;
  claimNumber: string;
  policyholderName: string;
  claimType: string;
  dateSubmitted: string;
  amount: number;
  status: string;
  description: string;
  assignedAdjuster: string;
  repairerName: string;
}

@Injectable({
  providedIn: 'root'
})
export class ClaimsService {
  private readonly apiUrl = '/api/claims';

  constructor(private http: HttpClient) {}

  getClaims(): Observable<Claim[]> {
    return this.http.get<Claim[]>(this.apiUrl);
  }

  getClaim(id: number): Observable<Claim> {
    return this.http.get<Claim>(`${this.apiUrl}/${id}`);
  }

  updateStatus(id: number, status: string): Observable<Claim> {
    return this.http.put<Claim>(`${this.apiUrl}/${id}/status`, { status });
  }

  createClaim(claim: Partial<Claim>): Observable<Claim> {
    return this.http.post<Claim>(this.apiUrl, claim);
  }
}