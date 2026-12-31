import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Bus } from '../../../models/bus.models';
import { BusService } from '../../../services/bus.service';
import { extractApiError } from '../../../services/error-utils';

@Component({
  selector: 'app-manage-buses',
  imports: [ReactiveFormsModule, FormsModule],
  templateUrl: './manage-buses.html',
  styleUrl: './manage-buses.css',
})
export class ManageBusesComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly busService = inject(BusService);

  protected readonly buses = signal<Bus[]>([]);
  protected readonly searchTerm = signal('');
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly successMessage = signal<string | null>(null);

  protected readonly showFormModal = signal(false);
  protected readonly editingBus = signal<Bus | null>(null);
  protected readonly isSaving = signal(false);
  protected readonly formError = signal<string | null>(null);

  protected readonly deactivateTarget = signal<Bus | null>(null);
  protected readonly isDeactivating = signal(false);

  protected readonly filteredBuses = computed(() => {
    const query = this.searchTerm().trim().toLowerCase();
    if (!query) {
      return this.buses();
    }
    return this.buses().filter(
      (bus) =>
        bus.registrationNumber.toLowerCase().includes(query) ||
        bus.operatorName.toLowerCase().includes(query) ||
        bus.busType.toLowerCase().includes(query)
    );
  });

  protected readonly busForm = this.fb.nonNullable.group({
    registrationNumber: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(20)]],
    operatorName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(150)]],
    busType: ['AC Sleeper', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
    seatCapacity: [40, [Validators.required, Validators.min(1), Validators.max(200)]],
    isActive: [true],
  });

  ngOnInit(): void {
    this.loadBuses();
  }

  protected loadBuses(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    this.busService.getBuses().subscribe({
      next: (data) => {
        this.buses.set(data);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set(extractApiError(err, 'Unable to load buses.'));
        this.isLoading.set(false);
      },
    });
  }

  protected openAddModal(): void {
    this.editingBus.set(null);
    this.formError.set(null);
    this.busForm.reset({
      registrationNumber: '',
      operatorName: '',
      busType: 'AC Sleeper',
      seatCapacity: 40,
      isActive: true,
    });
    this.showFormModal.set(true);
  }

  protected openEditModal(bus: Bus): void {
    this.editingBus.set(bus);
    this.formError.set(null);
    this.busForm.reset({
      registrationNumber: bus.registrationNumber,
      operatorName: bus.operatorName,
      busType: bus.busType,
      seatCapacity: bus.seatCapacity,
      isActive: bus.isActive,
    });
    this.showFormModal.set(true);
  }

  protected closeFormModal(): void {
    if (!this.isSaving()) {
      this.showFormModal.set(false);
      this.formError.set(null);
    }
  }

  protected saveBus(): void {
    if (this.busForm.invalid) {
      this.busForm.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.formError.set(null);

    const payload = this.busForm.getRawValue();
    const editing = this.editingBus();

    const request$ = editing
      ? this.busService.updateBus(editing.id, payload)
      : this.busService.createBus(payload);

    request$.subscribe({
      next: () => {
        this.isSaving.set(false);
        this.showFormModal.set(false);
        this.successMessage.set(editing ? 'Bus updated successfully.' : 'Bus added successfully.');
        this.loadBuses();
      },
      error: (err) => {
        this.isSaving.set(false);
        this.formError.set(extractApiError(err, 'Unable to save bus.'));
      },
    });
  }

  protected openDeactivateModal(bus: Bus): void {
    this.deactivateTarget.set(bus);
  }

  protected closeDeactivateModal(): void {
    if (!this.isDeactivating()) {
      this.deactivateTarget.set(null);
    }
  }

  protected confirmDeactivate(): void {
    const target = this.deactivateTarget();
    if (!target) {
      return;
    }

    this.isDeactivating.set(true);
    this.busService.deactivateBus(target.id).subscribe({
      next: () => {
        this.isDeactivating.set(false);
        this.deactivateTarget.set(null);
        this.successMessage.set(`Bus ${target.registrationNumber} deactivated.`);
        this.loadBuses();
      },
      error: (err) => {
        this.isDeactivating.set(false);
        this.deactivateTarget.set(null);
        this.errorMessage.set(extractApiError(err, 'Unable to deactivate bus.'));
      },
    });
  }
}
