import { Component, inject, Input, OnChanges, SimpleChanges } from '@angular/core';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { FormsModule } from '@angular/forms';
import { Customer } from '../customer/customer';
import { HttpClient } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';


@Component({
  selector: 'app-customer-modal',
  imports: [FormsModule, CommonModule],
  templateUrl: './customer-modal.html',
  styleUrl: './customer-modal.css'
})
export class CustomerModal {
  @Input() customerData: any; // <-- This receives data from parent
  isEdit: boolean = false;

  httpClient = inject(HttpClient);

  constructor(private toastr: ToastrService) {}

  customerModel = {
    customerID: 0,
    customerName: '',
    customerEmail: '',
    customerPhone: '',
    registrationDate: Date.now()
  };

  setCustomer(customer: any) {
    if (customer) {
      this.isEdit = true;
      this.customerModel = { ...customer };
      console.log('Editing customer:', this.customerModel);
    } else {
      this.isEdit = false;
      this.customerModel = {
        customerID: 0,
        customerName: '',
        customerEmail: '',
        customerPhone: '',
        registrationDate: Date.now()
      };
    }
  }

  ngOnInit(): void {
    this.customerDetails();
  }

  private modalservice = inject(NgbModal);
  closeModal() {
    this.modalservice.dismissAll();
    this.customerDetails();
  }

  customerDTO: any[] = [];
  customerDetails() {
    let _url = 'http://localhost:5168/api/Customer/GetCustomerData';

    this.httpClient
      .get<any[]>(_url)

      .subscribe(data => {
        this.customerDTO = data;
        console.log(this.customerDTO);
      });
  }

  saveCustomer(formValue: any) {
    let _url = 'http://localhost:5168/api/Customer/SaveCustomerData';

    let httpOptions = {
      headers: {
        Authorization: 'New Project',
        'Content-Type': 'application/json'
      }
    };

    this.httpClient.post(_url, formValue, httpOptions).subscribe({
      next: v => console.log(v),
      error: e => console.error(e),
      complete: () => {
       // alert('Customer added Successfully!' + JSON.stringify(formValue));
       this.toastr.success('Customer updated successfully!', 'Success', {
        toastClass: 'my-toast',
      });

        this.closeModal();
        this.customerDetails();
      }
    });
  }

  updateCustomer(customerModel: any) {
    console.log('Updating customer with data:', this.customerModel);
    let _url = 'http://localhost:5168/api/Customer/UpdateCustomerData';

    this.httpClient.put(_url, this.customerModel).subscribe({
      next: () => {
        alert('Customer updated successfully!');
        this.closeModal();
        this.customerDetails();
      },
      error: err => console.error(err)
    });
  }
}
