
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { ClaimsService, Claim } from './services/claims';

import {
  DocumentsService,
  ClaimDocument
} from './services/documents';

import {
  RepairerMessagesService,
  RepairerMessage
} from './services/repairer-messages';
@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {
  claims: Claim[] = [];
  documents: ClaimDocument[] = [];

  loading = true;
  errorMessage = '';
  successMessage = '';

  searchTerm = '';
  selectedStatus = 'All';
  activeSection = 'Dashboard';

  showNewClaimForm = false;
  savingClaim = false;

  newClaim: Partial<Claim> = this.createEmptyClaim();

  // Document management
  selectedUploadClaimId: number | null = null;
selectedFilterClaimId: number | null = null;
  selectedFile: File | null = null;
  uploadingDocument = false;
  documentsLoading = false;
  documentError = '';
  documentMessage = '';

  // Repairer communication
repairerMessages: RepairerMessage[] = [];
messagesLoading = false;
sendingMessage = false;

selectedMessageClaimId: number | null = null;

newMessage = {
  subject: '',
  message: ''
};

messageError = '';
messageSuccess = '';

  constructor(
    private claimsService: ClaimsService,
    private documentsService: DocumentsService,
    private repairerMessagesService: RepairerMessagesService
  ) {}

  ngOnInit(): void {
    this.loadClaims();
  }

navigateTo(section: string): void {
  this.activeSection = section;
  this.showNewClaimForm = false;
  this.successMessage = '';

  if (section === 'Documents') {
    this.loadDocuments();
  }

  if (section === 'Repairer Communication') {
    this.loadRepairerMessages();
  }
}


  createEmptyClaim(): Partial<Claim> {
    return {
      claimNumber: '',
      policyholderName: '',
      claimType: 'Auto',
      amount: 0,
      status: 'Pending Review',
      description: '',
      assignedAdjuster: 'Sarah Johnson',
      repairerName: ''
    };
  }

  loadClaims(): void {
    this.loading = true;
    this.errorMessage = '';

    this.claimsService.getClaims().subscribe({
      next: (data) => {
        this.claims = data;
        this.loading = false;
      },
      error: (error) => {
        console.error('Failed to load claims:', error);
        this.errorMessage = 'Unable to load claims. Please try again.';
        this.loading = false;
      }
    });
  }

  get filteredClaims(): Claim[] {
    return this.claims.filter(claim => {
      const matchesSearch =
        claim.claimNumber.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        claim.policyholderName.toLowerCase().includes(this.searchTerm.toLowerCase());

      const matchesStatus =
        this.selectedStatus === 'All' ||
        claim.status === this.selectedStatus;

      return matchesSearch && matchesStatus;
    });
  }

  get pendingCount(): number {
    return this.claims.filter(c => c.status === 'Pending Review').length;
  }

  get inProgressCount(): number {
    return this.claims.filter(c => c.status === 'In Progress').length;
  }

  get resolvedCount(): number {
    return this.claims.filter(c => c.status === 'Resolved').length;
  }

  updateStatus(claim: Claim, status: string): void {
    this.claimsService.updateStatus(claim.id, status).subscribe({
      next: (updatedClaim) => {
        this.claims = this.claims.map(c =>
          c.id === updatedClaim.id ? updatedClaim : c
        );
        this.successMessage = 'Claim status updated successfully!';
      },
      error: (error) => {
        console.error('Failed to update claim:', error);
        alert('Unable to update claim status.');
      }
    });
  }

  createClaim(): void {
    if (
      !this.newClaim.claimNumber?.trim() ||
      !this.newClaim.policyholderName?.trim() ||
      !this.newClaim.repairerName?.trim() ||
      !this.newClaim.description?.trim() ||
      !this.newClaim.amount ||
      this.newClaim.amount <= 0
    ) {
      alert('Please complete all required fields and enter a valid amount.');
      return;
    }

    this.savingClaim = true;
    this.successMessage = '';

    this.claimsService.createClaim({
      ...this.newClaim,
      dateSubmitted: new Date().toISOString()
    }).subscribe({
      next: (createdClaim) => {
        this.claims = [
          createdClaim,
          ...this.claims.filter(c => c.id !== createdClaim.id)
        ];

        this.searchTerm = '';
        this.selectedStatus = 'All';
        this.activeSection = 'Dashboard';

        this.newClaim = this.createEmptyClaim();
        this.showNewClaimForm = false;
        this.savingClaim = false;

        this.successMessage = 'Claim created successfully!';
      },
      error: (error) => {
        console.error('Failed to create claim:', error);
        this.savingClaim = false;

        alert(
          error.status === 409
            ? 'This claim number already exists.'
            : 'Unable to create claim. Please try again.'
        );
      }
    });
  }

  // DOCUMENT MANAGEMENT

loadDocuments(): void {
  this.documentsLoading = true;
  this.documentError = '';

  const claimId = this.selectedFilterClaimId ?? undefined;

  this.documentsService.getDocuments(claimId).subscribe({
    next: (data) => {
      this.documents = data;
      this.documentsLoading = false;
    },
    error: (error) => {
      console.error('Failed to load documents:', error);
      this.documentError = 'Unable to load documents.';
      this.documentsLoading = false;
    }
  });
}

onDocumentFilterChange(event: Event): void {
  const value = (event.target as HTMLSelectElement).value;

  this.selectedFilterClaimId = value ? Number(value) : null;
  this.loadDocuments();
}


  onDocumentFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedFile = input.files?.[0] ?? null;
    this.documentMessage = '';
    this.documentError = '';
  }

  uploadDocument(): void {
  if (!this.selectedUploadClaimId) {
    this.documentError = 'Please select a claim.';
    return;
  }

  if (!this.selectedFile) {
    this.documentError = 'Please select a document.';
    return;
  }

  this.uploadingDocument = true;
  this.documentError = '';
  this.documentMessage = '';

  this.documentsService
    .uploadDocument(this.selectedUploadClaimId, this.selectedFile)
    .subscribe({
      next: () => {
        this.uploadingDocument = false;
        this.selectedFile = null;
        this.documentMessage = 'Document uploaded successfully!';

        this.loadDocuments();
      },
      error: (error) => {
        console.error('Upload failed:', error);
        this.uploadingDocument = false;
        this.documentError =
          error.error?.message ||
          error.error ||
          'Unable to upload document.';
      }
    });
}

  deleteDocument(document: ClaimDocument): void {
    if (!confirm(`Delete "${document.fileName}"?`)) {
      return;
    }

    this.documentsService.deleteDocument(document.id).subscribe({
      next: () => {
        this.documentMessage = 'Document deleted successfully!';
        this.loadDocuments();
      },
      error: (error) => {
        console.error('Document deletion failed:', error);
        this.documentError = 'Unable to delete document.';
      }
    });
  }

  onSearch(event: Event): void {
    this.searchTerm = (event.target as HTMLInputElement).value;
  }

  onStatusChange(event: Event): void {
    this.selectedStatus = (event.target as HTMLSelectElement).value;
  }


  loadRepairerMessages(): void {
  this.messagesLoading = true;
  this.messageError = '';

  const claimId = this.selectedMessageClaimId ?? undefined;

  this.repairerMessagesService.getMessages(claimId).subscribe({
    next: (data) => {
      this.repairerMessages = data;
      this.messagesLoading = false;
    },
    error: (error) => {
      console.error('Failed to load repairer messages:', error);
      this.messageError = 'Unable to load communication history.';
      this.messagesLoading = false;
    }
  });
}

onMessageClaimChange(event: Event): void {
  const value = (event.target as HTMLSelectElement).value;

  this.selectedMessageClaimId = value
    ? Number(value)
    : null;

  this.loadRepairerMessages();
}

sendRepairerMessage(): void {
  if (!this.selectedMessageClaimId) {
    this.messageError = 'Please select a claim.';
    return;
  }

  if (!this.newMessage.subject.trim() ||
      !this.newMessage.message.trim()) {
    this.messageError = 'Please enter both subject and message.';
    return;
  }

  this.sendingMessage = true;
  this.messageError = '';
  this.messageSuccess = '';

  this.repairerMessagesService.sendMessage({
    claimId: this.selectedMessageClaimId,
    subject: this.newMessage.subject.trim(),
    message: this.newMessage.message.trim()
  }).subscribe({
    next: () => {
      this.newMessage = {
        subject: '',
        message: ''
      };

      this.sendingMessage = false;
      this.messageSuccess = 'Message recorded successfully!';

      this.loadRepairerMessages();
    },
    error: (error) => {
      console.error('Failed to record message:', error);
      this.sendingMessage = false;
      this.messageError = 'Unable to record message. Please try again.';
    }
  });
}
}
