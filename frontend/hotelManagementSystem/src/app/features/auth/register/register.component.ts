import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  AbstractControl,
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
})
export class RegisterComponent {
  isUserRegistering = false;
  errorMessage = '';

  registerForm: FormGroup;

  constructor(
    private formBuilder: FormBuilder,
    private authService: AuthService,
    private router: Router,
  ) {
    this.registerForm = this.formBuilder.nonNullable.group(
      {
        fullName: ['', [Validators.required, Validators.minLength(2)]],
        email: ['', [Validators.required, Validators.email]],
        password: ['', [Validators.required, Validators.minLength(6)]],
        confirmPassword: ['', [Validators.required]],
      },
      { validators: this.passwordsMatchValidator },
    );
  }

  get fullName() {
    return this.registerForm.controls['fullName'];
  }

  get email() {
    return this.registerForm.controls['email'];
  }

  get password() {
    return this.registerForm.controls['password'];
  }

  get confirmPassword() {
    return this.registerForm.controls['confirmPassword'];
  }

  submit(): void {
    this.errorMessage = '';

    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.isUserRegistering = true;
    const { fullName, email, password } = this.registerForm.getRawValue();

    this.authService
      .register({ fullName, email, password })
      .pipe(finalize(() => (this.isUserRegistering = false)))
      .subscribe({
        next: () => void this.router.navigate(['/app']),
        error: (error) => {
          this.errorMessage = this.getErrorMessage(error);
        },
      });
  }

  private passwordsMatchValidator(
    control: AbstractControl,
  ): ValidationErrors | null {
    const password = control.get('password')?.value;
    const confirmPassword = control.get('confirmPassword')?.value;

    return password && confirmPassword && password !== confirmPassword
      ? { passwordsDoNotMatch: true }
      : null;
  }

  private getErrorMessage(error: {
    error?: { message?: string; errors?: Record<string, string[]> };
    status?: number;
  }): string {
    if (error.error?.message) {
      return error.error.message;
    }

    if (error.error?.errors) {
      return (
        Object.values(error.error.errors).flat()[0] ??
        'Please check the registration details.'
      );
    }

    if (error.status === 0) {
      return 'The server is unavailable. Please try again later.';
    }

    return 'Registration failed. Please try again.';
  }
}
