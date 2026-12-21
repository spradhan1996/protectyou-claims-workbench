
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface ClaimDocument {
  id: number;
  claimId: number;
  fileName: string;
  storedFileName: string;
  contentType: string;
  fileSize: number;
  uploadedAt: string;
}

@Injectable({
  providedIn: 'root'
})
export class DocumentsService {
  private readonly apiUrl = '/api/documents';

  constructor(private http: HttpClient) {}

  getDocuments(claimId?: number): Observable<ClaimDocument[]> {
    const url = claimId
      ? `${this.apiUrl}?claimId=${claimId}`
      : this.apiUrl;

    return this.http.get<ClaimDocument[]>(url);
  }

  uploadDocument(claimId: number, file: File): Observable<ClaimDocument> {
    const formData = new FormData();
    formData.append('claimId', claimId.toString());
    formData.append('file', file);

    return this.http.post<ClaimDocument>(
      `${this.apiUrl}/upload`,
      formData
    );
  }

  deleteDocument(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
