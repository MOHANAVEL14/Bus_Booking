import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { extractApiError } from '../../services/error-utils';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class LoginComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly infoBanner = signal<string | null>(null);
  protected readonly successBanner = signal<string | null>(null);
  protected readonly returnUrl = signal<string | null>(null);

  protected readonly loginForm = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email, Validators.maxLength(255)]],
    password: ['', [Validators.required]],
  });

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      const target = params.get('returnUrl');
      this.returnUrl.set(this.sanitizeReturnUrl(target));

      if (params.get('registered') === 'true') {
        this.successBanner.set('Account created successfully. Please log in to continue.');
      }

      if (params.get('sessionExpired') === 'true') {
        this.infoBanner.set('Your session has expired. Please sign in again.');
      } else if (params.get('reason') === 'auth_required') {
        this.infoBanner.set('Please log in or register to continue booking or access that page.');
      }
    });
  }

  protected onSubmit(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    this.authService.login(this.loginForm.getRawValue()).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        const target = this.returnUrl();
        const isAdmin = this.authService.isAdmin();

        if (target) {
          if (target.startsWith('/admin') && !isAdmin) {
            this.router.navigateByUrl('/trips');
            return;
          }
          this.router.navigateByUrl(target);
          return;
        }

        this.router.navigate([isAdmin ? '/admin' : '/trips']);
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set(extractApiError(err, 'Invalid email or password.'));
      },
    });
  }

  private sanitizeReturnUrl(url: string | null): string | null {
    if (!url || !url.startsWith('/') || url.startsWith('//')) {
      return null;
    }
    return url;
  }
}
