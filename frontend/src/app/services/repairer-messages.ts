
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface RepairerMessage {
  id: number;
  claimId: number;
  repairerName: string;
  subject: string;
  message: string;
  direction: string;
  sentAt: string;
}

@Injectable({
  providedIn: 'root'
})
export class RepairerMessagesService {
  private readonly apiUrl = '/api/repairermessages';

  constructor(private http: HttpClient) {}

  getMessages(claimId?: number): Observable<RepairerMessage[]> {
    const url = claimId
      ? `${this.apiUrl}?claimId=${claimId}`
      : this.apiUrl;

    return this.http.get<RepairerMessage[]>(url);
  }

  sendMessage(message: {
    claimId: number;
    subject: string;
    message: string;
  }): Observable<RepairerMessage> {
    return this.http.post<RepairerMessage>(
      this.apiUrl,
      message
    );
  }
}
