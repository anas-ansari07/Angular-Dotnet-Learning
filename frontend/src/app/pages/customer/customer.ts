import { Component, inject, Input, OnChanges, SimpleChanges } from '@angular/core';
import { RouterModule } from '@angular/router';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { CustomerModal } from '../customer-modal/customer-modal';
import { HttpClient } from '@angular/common/http';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-customer',
  imports: [RouterModule],
  templateUrl: './customer.html',
  styleUrl: './customer.css'
})
export class Customer {
  httpClient = inject(HttpClient);
  private modalservice = inject(NgbModal);
  customerDTO: any[] = [];
  iSEdit: boolean = false;

  constructor(private toastr: ToastrService) {}

  openModal() {
    this.modalservice.open(CustomerModal);
  }

  openEditModal(customer: any) {
    const modalRef = this.modalservice.open(CustomerModal);
    // call a method that will prefill the modal model
    modalRef.componentInstance.setCustomer(customer);
  }

  customerDetails() {
    let _url = 'http://localhost:5168/api/Customer/GetCustomerData';

    this.httpClient.get<any[]>(_url).subscribe(data => {
      this.customerDTO = data;
      console.log(this.customerDTO);
    });
  }

  onDelete(id: number) {
    let _url = `http://localhost:5168/api/Customer/DeleteCustomerData?CustomerID=${id}`;
    this.httpClient.delete(_url).subscribe({
      next: res => {
        this.toastr.success('Customer deleted successfully! ', 'Deleted',{
          toastClass: 'my-toast',
        });
        this.customerDetails(); // Refresh the customer list after deletion
      },
      error: err => {
        console.error('Error deleting customer:', err);
      }
    });
  }

  ngOnInit(): void {
    this.customerDetails();
  }
}
