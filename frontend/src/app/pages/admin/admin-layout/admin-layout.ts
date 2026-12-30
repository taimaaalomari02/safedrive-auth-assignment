import { Component, OnInit, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AdminSidebar } from '../admin-sidebar/admin-sidebar';
import { AdminHeader } from '../admin-header/admin-header';
import { AdminFooter } from '../admin-footer/admin-footer';
import { TemplateStyleService } from '../../../Core/services/template-style';

@Component({
  selector: 'app-admin-layout',
  standalone: true,
  imports: [RouterOutlet, AdminSidebar, AdminHeader, AdminFooter],
  templateUrl: './admin-layout.html',
})
export class AdminLayout implements OnInit {
  private styleService = inject(TemplateStyleService);

  ngOnInit(): void {
    this.styleService.useTemplate('admin');
  }
}
