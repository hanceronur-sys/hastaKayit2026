using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace hastaKayit2026.Data;

public class OndalikModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext baglam)
    {
        var deger = baglam.ValueProvider.GetValue(baglam.ModelName);
        if (deger == ValueProviderResult.None)
            return Task.CompletedTask;

        baglam.ModelState.SetModelValue(baglam.ModelName, deger);

        var metin = deger.FirstValue?.Trim();
        bool bosOlabilir = Nullable.GetUnderlyingType(baglam.ModelType) != null;

        if (string.IsNullOrEmpty(metin))
        {
            if (bosOlabilir)
                baglam.Result = ModelBindingResult.Success(null);
            else
                baglam.ModelState.TryAddModelError(baglam.ModelName,
                    $"{baglam.ModelMetadata.GetDisplayName()} alanı zorunludur.");
            return Task.CompletedTask;
        }

        metin = metin.Replace(" ", "").Replace(',', '.');

        if (decimal.TryParse(metin, NumberStyles.Number, CultureInfo.InvariantCulture, out var sonuc))
        {
            baglam.Result = ModelBindingResult.Success(sonuc);
        }
        else
        {
            baglam.ModelState.TryAddModelError(baglam.ModelName,
                $"{baglam.ModelMetadata.GetDisplayName()} geçerli bir sayı olmalıdır.");
        }

        return Task.CompletedTask;
    }
}

public class OndalikModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        var tip = context.Metadata.ModelType;
        return tip == typeof(decimal) || tip == typeof(decimal?)
            ? new OndalikModelBinder()
            : null;
    }
}
