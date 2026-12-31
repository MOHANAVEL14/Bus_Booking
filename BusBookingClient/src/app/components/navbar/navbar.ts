import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-navbar',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css',
})
export class NavbarComponent {
  protected readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  protected get userInitial(): string {
    const name = this.authService.currentUser()?.name?.trim();
    return name ? name[0].toUpperCase() : 'U';
  }

  protected logout(): void {
    this.authService.logout();
    this.router.navigate(['/']);
  }
}
