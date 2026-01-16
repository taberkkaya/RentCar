import { HttpInterceptorFn } from '@angular/common/http';

export const httpInterceptor: HttpInterceptorFn = (req, next) => {
  const endpoint = 'https://localhost:7020/';
  const url = req.url;
  let clone = req.clone({
    url: url.replace('/rent/', endpoint),
  });
  return next(clone);
};
