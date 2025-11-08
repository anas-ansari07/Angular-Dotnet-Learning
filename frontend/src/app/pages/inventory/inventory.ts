import { Component, inject } from '@angular/core';
import { FormsModule} from '@angular/forms';
import { HttpClient} from '@angular/common/http';
import { CommonModule, NgFor } from '@angular/common';


@Component({
  selector: 'app-inventory',
  imports: [FormsModule, CommonModule],
  templateUrl: './inventory.html',
  styleUrl: './inventory.css'
})
export class Inventory {

  httpClient = inject(HttpClient);
  inventoryDTO: any[] =[];

  inventoryModel = {
    productId: '',
    productName: '',
    stockQuantity: 0,
    reorderStock: 0
  };

  ngOnInit(): void {
     this.inventoryDetails();
  }

  inventoryDetails(){
    let _url = 'http://localhost:5168/api/Inventory/GetInventoryData';

    this.httpClient.get<any[]>(_url)
      .subscribe(data => 
        {
          this.inventoryDTO = data
          console.log(this.inventoryDTO);
        });
  }

  onSubmit(formValue : any): void {

    let _url = 'http://localhost:5168/api/Inventory/SaveInventoryData';

    let httpOptions ={
      headers: {
        Authorization: 'New Project',
        'Content-Type': 'application/json'
      }
    }

    this.httpClient.post(_url, formValue, httpOptions)
      .subscribe({
        next: v => console.log(v),
        error: e => console.error(e),
        complete: () => {
          alert('Inventory data submitted successfully!' + JSON.stringify(formValue));
           this.inventoryDetails();
        }   
      });
  }

  OnDelete(ProductID: any){
    
  }
}
