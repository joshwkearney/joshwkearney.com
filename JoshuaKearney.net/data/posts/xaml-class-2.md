## [A useful XAML class](/posts/xaml-class-2) ##

So recently, I've been doing some testing with XAML IValueConverters in my text editor project, and found it very tiring to constantly check for the correct types. And so this class was born.
```
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Xaml.Data;

namespace Edify.UI.XamlConverters {

    public abstract class ValueConverter<T, E> : IValueConverter {

        public object Convert(object value, Type targetType, object parameter, string language) {
            if (!targetType.IsAssignableFrom(typeof(E))) {
                throw new InvalidOperationException($"The target must be a {typeof(E).ToString()}");
            }

            if (!(value is T)) {
                throw new InvalidOperationException($"The value must be an {typeof(T).ToString()}");
            }

            return this.Convert((T)value, parameter, language);
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language) {
            if (!targetType.IsAssignableFrom(typeof(T))) {
                throw new InvalidOperationException($"The target must be a {typeof(T).ToString()}");
            }

            if (!(value is E)) {
                throw new InvalidOperationException($"The value must be an {typeof(E).ToString()}");
            }

            return this.ConvertBack((E)value, parameter, language);
        }

        public abstract E Convert(T value, object parameter, string language);

        public abstract T ConvertBack(E value, object parameter, string language);
    }
}
```

---