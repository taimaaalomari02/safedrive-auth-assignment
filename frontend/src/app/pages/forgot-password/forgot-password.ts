import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Auth } from '../../Core/services/auth';

@Component({
  selector: 'app-forgot-password',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './forgot-password.html',
  styleUrl: '../login/login.css',
})
export class ForgotPassword {
  private fb = inject(FormBuilder);
  private auth = inject(Auth);

  loading = signal<boolean>(false);
  submittedMessage = signal<string | null>(null);

  forgotForm = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
  });

  onSubmit(): void {
    if (this.forgotForm.invalid) {
      this.forgotForm.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.submittedMessage.set(null);

    this.auth.forgotPassword(this.forgotForm.getRawValue()).subscribe({
      next: () => {
        this.loading.set(false);
        this.submittedMessage.set(
          'If that email address is registered, we have sent a password reset link. Please check your inbox.'
        );
      },
      error: () => {
        this.loading.set(false);
        // Same message shown regardless to prevent email enumeration
        this.submittedMessage.set(
          'If that email address is registered, we have sent a password reset link. Please check your inbox.'
        );
      },
    });
  }
}
