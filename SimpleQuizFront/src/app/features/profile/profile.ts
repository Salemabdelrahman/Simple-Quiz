import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { AbstractControl, FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { DividerModule } from 'primeng/divider';
import { InputTextModule } from 'primeng/inputtext';
import { PasswordModule } from 'primeng/password';
import { UserProfile } from '../../core/models/auth.models';
import { AuthService } from '../../core/services/auth.service';

// Custom validator to check if newPassword and confirmNewPassword match
function passwordMatchValidator(c: AbstractControl) {
  return c.get('newPassword')?.value === c.get('confirmNewPassword')?.value
    ? null
    : { mismatch: true };
}

@Component({
  selector: 'app-profile',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    InputTextModule,
    ButtonModule,
    PasswordModule,
    DividerModule,
  ],
  templateUrl: './profile.html',
  styleUrl: './profile.scss',
})
export class Profile implements OnInit {
  // Services
  private auth = inject(AuthService);
  private fb = inject(FormBuilder);

  // Variables
  profile = signal<UserProfile | null>(null); // User profile data

  profileLoading = signal(false);
  profileSuccess = signal(false);
  profileError = signal('');

  pwLoading = signal(false);
  pwSuccess = signal(false);
  pwError = signal('');
  pSubmitted = signal(false);

  profileForm = this.fb.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
  });

  passwordForm = this.fb.group(
    {
      currentPassword: ['', Validators.required],
      newPassword: ['', [Validators.required, Validators.minLength(8)]],
      confirmNewPassword: ['', Validators.required],
    },
    { validators: passwordMatchValidator },
  );

  get pf() {
    return this.passwordForm.controls;
  }

  initials(): string {
    const p = this.profile();
    return `${p?.firstName[0] ?? ''}${p?.lastName[0] ?? ''}`.toUpperCase();
  }

  ngOnInit(): void {
    this.auth.getProfile().subscribe((p) => {
      this.profile.set(p);
      this.profileForm.patchValue({ firstName: p.firstName, lastName: p.lastName });
    });
  }

  // ============= Save Profile =============
  saveProfile(): void {
    if (this.profileForm.invalid) return;
    this.profileLoading.set(true);
    this.profileSuccess.set(false);
    this.profileError.set('');
    this.auth.updateProfile(this.profileForm.value as any).subscribe({
      next: () => {
        this.profileSuccess.set(true);
        this.profileLoading.set(false);
        this.auth.getProfile().subscribe((p) => {
          this.profile.set(p);
          this.auth.updateCurrentUser(p.firstName, p.lastName);
        });
      },
      error: (err) => {
        this.profileError.set(err.error?.title ?? 'Update failed.');
        this.profileLoading.set(false);
      },
    });
  }

  // ============= Change Password =============
  changePassword(): void {
    this.pSubmitted.set(true);
    if (this.passwordForm.invalid) return;
    this.pwLoading.set(true);
    this.pwSuccess.set(false);
    this.pwError.set('');
    this.auth.changePassword(this.passwordForm.value as any).subscribe({
      next: () => {
        this.pwSuccess.set(true);
        this.pwLoading.set(false);
        this.passwordForm.reset();
        this.pSubmitted.set(false);
      },
      error: (err) => {
        this.pwError.set(err.error?.title ?? 'Password change failed.');
        this.pwLoading.set(false);
      },
    });
  }
}
