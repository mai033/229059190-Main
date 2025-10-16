import { Component } from '@angular/core';

import { ProductService } from '../../services/product.service';
import { Product } from '../../entities/product.entities';

@Component({
	moduleId: module.id,
	templateUrl: 'featured.component.html'
})

export class FeaturedComponent {
	
	products: Product[];
	
	constructor(private productService: ProductService ) {	
		this.productService.featured().subscribe(data => this.products = data);
	}
	
}




