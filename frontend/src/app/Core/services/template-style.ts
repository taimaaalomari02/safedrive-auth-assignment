import { Service, inject } from '@angular/core';
import { DOCUMENT } from '@angular/common';

@Service()
export class TemplateStyleService {
  private doc = inject(DOCUMENT);

  useTemplate(type: 'public' | 'admin' | 'notfound'): void {
    this.doc.querySelectorAll('link[data-template-css]').forEach(el => el.remove());
    this.doc.querySelectorAll('script[data-template-js]').forEach(el => el.remove());

    const cssFiles =
      type === 'public'
        ? [
            'assets/css/bootstrap/bootstrap.css',
            'assets/fonts/ionicons/css/ionicons.min.css',
            'assets/fonts/fontawesome/css/font-awesome.min.css',
            'assets/css/helpers.css',
            'assets/css/style.css',
            'assets/css/landing-2.css',
            'assets/css/upgrade.css'
          ]
        : type === 'admin'
        ? ['admin-assets/css/app.css']
        : ['NotFound/css/style.css'];

    const jsFiles =
      type === 'public'
        ? [
            'assets/js/bootstrap.bundle.min.js',
            'assets/js/main.js'
          ]
        : type === 'admin'
        ? ['admin-assets/js/app.js']
        : [];

    for (const href of cssFiles) {
      const link = this.doc.createElement('link');
      link.rel = 'stylesheet';
      link.href = href;
      link.setAttribute('data-template-css', type);
      this.doc.head.appendChild(link);
    }

       for (const src of jsFiles) {
      const script = this.doc.createElement('script');
      script.src = src;
      if (type === 'admin') {
        script.type = 'module';
      } else {
        script.defer = true;
      }
      script.setAttribute('data-template-js', type);
      this.doc.body.appendChild(script);
    }

  }
}
