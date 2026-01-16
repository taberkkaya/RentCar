import { httpResource } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  effect,
  inject,
  signal,
  ViewEncapsulation,
} from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import Blank from 'apps/admin/src/components/blank/blank';

import { Result } from 'apps/admin/src/models/result.model';
import { initialUser, UserModel } from 'apps/admin/src/models/user.model';
import {
  BreadcrumbModel,
  BreadcrumbService,
} from 'apps/admin/src/services/breadcrumb';

@Component({
  imports: [Blank],
  templateUrl: './detail.html',
  encapsulation: ViewEncapsulation.None,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export default class Detail {
  readonly id = signal<string>('');
  readonly breadcrumbs = signal<BreadcrumbModel[]>([]);
  readonly result = httpResource<Result<UserModel>>(
    () => `/rent/users/${this.id()}`
  );
  readonly loading = computed(() => this.result.isLoading());
  readonly data = computed(() => this.result.value()?.data ?? initialUser);
  readonly #activated = inject(ActivatedRoute);
  readonly #breadcrumb = inject(BreadcrumbService);
  readonly pageTitle = computed(() => this.data().firstName + " " + this.data().lastName);


  constructor() {
    this.#activated.params.subscribe((res) => {
      this.id.set(res['id']);
    });

    effect(() => {
      const breadCrumbs: BreadcrumbModel[] = [
        {
          title: 'Kullanıcılar',
          icon: 'bi-people',
          url: '/users',
        },
      ];

      if(this.data()){
        this.breadcrumbs.set(breadCrumbs);
         this.breadcrumbs.update((prev) => [
        ...prev,
        {
          title: this.data().fullName,
          icon: 'bi-zoom-in',
          url: `/rent/detail/${this.id()}`,
          isActive: true,
        },
      ]);

      this.#breadcrumb.reset(this.breadcrumbs());
      }
    });
  }
}
