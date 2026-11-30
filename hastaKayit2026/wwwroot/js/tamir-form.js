// Tamir bakım formu (Create + Edit ortak)
(function () {
    // ── 1) Kayıtlı hasta / dışarıdan hasta alanlarını değiştir ──
    const kayitliAlan = document.getElementById('kayitliHastaAlani');
    const disAlan = document.getElementById('disHastaAlani');

    function guncelle() {
        const disaridan = document.getElementById('hastaTipiDisaridan').checked;
        kayitliAlan.classList.toggle('d-none', disaridan);
        disAlan.classList.toggle('d-none', !disaridan);
    }

    document.querySelectorAll('input[name="DisaridanMi"]')
        .forEach(r => r.addEventListener('change', guncelle));

    // ── 2) Stoktan cihaz seçilince marka / model / seri no otomatik dolsun ──
    //    Veri sayfadaki <script type="application/json" id="stokBilgileri"> bloğundan okunur.
    const veri = document.getElementById('stokBilgileri');
    const secim = document.getElementById('StokId');
    if (!veri || !secim) return;

    const stoklar = JSON.parse(veri.textContent);

    secim.addEventListener('change', function () {
        const cihaz = stoklar[this.value];
        if (!cihaz) return;

        document.getElementById('MarkaAd').value = cihaz.marka;
        document.getElementById('ModelAd').value = cihaz.model;
        document.getElementById('SeriNumarasi').value = cihaz.seri;
    });
})();
