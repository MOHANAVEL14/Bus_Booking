import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { extractApiError } from '../../services/error-utils';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class RegisterComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly returnUrl = signal<string | null>(null);

  protected readonly registerForm = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(255)]],
    password: [
      '',
      [
        Validators.required,
        Validators.minLength(8),
        Validators.maxLength(100),
        Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$/),
      ],
    ],
  });

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      const target = params.get('returnUrl');
      if (target && target.startsWith('/') && !target.startsWith('//')) {
        this.returnUrl.set(target);
      }
    });
  }

  protected get passwordValue(): string {
    return this.registerForm.controls.password.value;
  }

  protected get hasMinLength(): boolean {
    return this.passwordValue.length >= 8;
  }

  protected get hasUpper(): boolean {
    return /[A-Z]/.test(this.passwordValue);
  }

  protected get hasLower(): boolean {
    return /[a-z]/.test(this.passwordValue);
  }

  protected get hasDigit(): boolean {
    return /\d/.test(this.passwordValue);
  }

  protected onSubmit(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    this.authService.register(this.registerForm.getRawValue()).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        this.router.navigate(['/login'], {
          queryParams: {
            registered: 'true',
            ...(this.returnUrl() ? { returnUrl: this.returnUrl() } : {}),
          },
        });
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set(extractApiError(err, 'Registration failed. Please try again.'));
      },
    });
  }
}
