import { Component, OnInit, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Header } from '../header/header';
import { Footer } from '../footer/footer';
import { TemplateStyleService } from '../../Core/services/template-style';

@Component({
  selector: 'app-public-layout',
  standalone: true,
  imports: [RouterOutlet, Header, Footer],
  templateUrl: './public-layout.html',
})
export class PublicLayout implements OnInit {
  private styleService = inject(TemplateStyleService);

  ngOnInit(): void {
    this.styleService.useTemplate('public');
  }
}
