import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'splitCamelCase'
})
export class SplitCamelCasePipe implements PipeTransform {
  transform(value: string | undefined): string {
    if (!value) return '';
    // Insert a space between lowercase-uppercase letters
    return value.replace(/([a-z])([A-Z])/g, '$1 $2');
  }
}

