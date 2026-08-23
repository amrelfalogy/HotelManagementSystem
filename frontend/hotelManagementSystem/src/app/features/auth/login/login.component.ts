import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css',
})
export class LoginComponent {
  isUserLoggingIn = false;
  errorMessage = '';

  loginForm: FormGroup;

  constructor(
    private formBuilder: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private activatedRoute: ActivatedRoute,
  ) {
    this.loginForm = this.formBuilder.nonNullable.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required]],
    });
  }

  get email() {
    return this.loginForm.controls['email'];
  }

  get password() {
    return this.loginForm.controls['password'];
  }

  submit(): void {
    this.errorMessage = '';

    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.isUserLoggingIn = true;

    this.authService
      .login(this.loginForm.getRawValue())
      .pipe(finalize(() => (this.isUserLoggingIn = false)))
      .subscribe({
        next: () => {
          const returnUrl =
            this.activatedRoute.snapshot.queryParamMap.get('returnUrl');
          const destination = returnUrl?.startsWith('/') ? returnUrl : '/app';
          void this.router.navigateByUrl(destination);
        },
        error: (error) => {
          this.errorMessage = this.getErrorMessage(error);
        },
      });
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
        'Please check your login details.'
      );
    }

    if (error.status === 0) {
      return 'The server is unavailable. Please try again later.';
    }

    return 'Invalid email or password.';
  }
}
