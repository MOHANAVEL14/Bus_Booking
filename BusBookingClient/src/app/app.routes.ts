import { Routes } from '@angular/router';
import { adminGuard, authGuard, guestGuard } from './guards/auth.guard';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/home/home').then((m) => m.HomeComponent),
    title: 'Home — SwiftBus',
  },
  {
    path: 'trips',
    loadComponent: () => import('./pages/trips/trips').then((m) => m.TripsComponent),
    title: 'Trips — SwiftBus',
  },
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () => import('./pages/login/login').then((m) => m.LoginComponent),
    title: 'Login — SwiftBus',
  },
  {
    path: 'register',
    canActivate: [guestGuard],
    loadComponent: () => import('./pages/register/register').then((m) => m.RegisterComponent),
    title: 'Register — SwiftBus',
  },
  {
    path: 'trips/:tripId/book',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/book-trip/book-trip').then((m) => m.BookTripComponent),
    title: 'Book Seats — SwiftBus',
  },
  {
    path: 'my-bookings',
    canActivate: [authGuard],
    loadComponent: () => import('./pages/my-bookings/my-bookings').then((m) => m.MyBookingsComponent),
    title: 'My Bookings — SwiftBus',
  },
  {
    path: 'admin',
    canActivate: [adminGuard],
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./pages/admin/admin-dashboard/admin-dashboard').then((m) => m.AdminDashboardComponent),
        title: 'Admin Dashboard — SwiftBus',
      },
      {
        path: 'buses',
        loadComponent: () =>
          import('./pages/admin/manage-buses/manage-buses').then((m) => m.ManageBusesComponent),
        title: 'Manage Buses — SwiftBus',
      },
      {
        path: 'trips',
        loadComponent: () =>
          import('./pages/admin/manage-trips/manage-trips').then((m) => m.ManageTripsComponent),
        title: 'Manage Trips — SwiftBus',
      },
    ],
  },
  {
    path: '**',
    redirectTo: '',
  },
];
