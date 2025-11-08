import { Routes } from '@angular/router';
import { Dashboard } from './pages/dashboard/dashboard';
import { Inventory } from './pages/inventory/inventory';
import { Customer } from './pages/customer/customer';
import { Login } from './pages/login/login';
import { Register } from './pages/register/register';
import { CustomerModal } from './pages/customer-modal/customer-modal';

export const routes: Routes = [
    { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
    { path: 'dashboard' ,component: Dashboard },
   // { path: '**',redirectTo:'dashboard' },
    { path: 'inventory',component:Inventory },
    { path: 'customer',component:Customer },
    { path: 'login',component:Login },
    { path: 'register',component:Register },
    { path: 'customermodal',component:CustomerModal }

];
