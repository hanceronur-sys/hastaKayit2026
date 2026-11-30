// Satış formu (Create + Edit ortak): fiyat önizleme, ödeme dağılımı, cihaz yönü
(function () {
    const para = new Intl.NumberFormat('tr-TR', { style: 'currency', currency: 'TRY' });

    // C# Math.Round(x, 2, MidpointRounding.AwayFromZero) karşılığı
    const yuvarla = x => Math.sign(x) * Math.round((Math.abs(x) + Number.EPSILON) * 100) / 100;
    const oku = id => parseFloat(document.getElementById(id).value) || 0;

    // ⚠️ Satis.Hesapla() ile AYNI formül
    function hesapla() {
        const satisFiyati = yuvarla(oku('ListeFiyati') - oku('SGKOdemesi'));
        const indirimTL   = yuvarla(satisFiyati * oku('IndirimYuzde') / 100);
        const adet        = parseInt(document.getElementById('SatisAdet')?.value) || 1;
        const toplam      = yuvarla((satisFiyati - indirimTL) * adet);
        return { satisFiyati, indirimTL, toplam };
    }

    const odenen = () => yuvarla(oku('NakitTutar') + oku('KrediKartiTutar') + oku('HesapTutar'));

    function odemeDurumunuGuncelle() {
        const { toplam } = hesapla();
        const kalan = yuvarla(toplam - odenen());
        const kutu = document.getElementById('odemeDurumu');

        if (kalan === 0) {
            kutu.className = 'small mb-3 text-success';
            kutu.innerHTML = '<i class="bi bi-check-circle"></i> Ödeme tutarları toplam tutarla eşleşiyor (' + para.format(toplam) + ').';
        } else if (kalan > 0) {
            kutu.className = 'small mb-3 text-warning-emphasis';
            kutu.innerHTML = '<i class="bi bi-exclamation-circle"></i> Kalan ödeme: <strong>' + para.format(kalan) + '</strong> (toplam ' + para.format(toplam) + ')';
        } else {
            kutu.className = 'small mb-3 text-danger';
            kutu.innerHTML = '<i class="bi bi-x-circle"></i> Ödeme tutarları toplamı <strong>' + para.format(-kalan) + '</strong> fazla (toplam ' + para.format(toplam) + ')';
        }
    }

    //  Hesapla butonu: satış fiyatı / indirim / toplamı gösterir
    document.getElementById('btnHesapla').addEventListener('click', function () {
        const s = hesapla();
        document.getElementById('gosterSatisFiyati').textContent = para.format(s.satisFiyati);
        document.getElementById('gosterIndirimTL').textContent   = para.format(s.indirimTL);
        document.getElementById('gosterToplamTutar').textContent = para.format(s.toplam);

        const kutu = document.getElementById('hesapKutusu');
        kutu.classList.remove('alert-light', 'alert-warning');
        kutu.classList.add('alert-info');
        document.getElementById('hesapAciklama').textContent = 'Hesaplandı. Fiyatı değiştirirseniz tekrar "Hesapla"ya basın.';

        // Henüz hiç ödeme girilmemişse toplamı nakite yaz (kolaylık)
        if (odenen() === 0 && s.toplam > 0)
            document.getElementById('NakitTutar').value = s.toplam.toFixed(2);

        odemeDurumunuGuncelle();
    });

    // Fiyat değişince önizleme eskimiş olur → kullanıcıyı uyar
    document.querySelectorAll('.fiyat-girdi, #SatisAdet').forEach(el =>
        el.addEventListener('input', function () {
            const kutu = document.getElementById('hesapKutusu');
            kutu.classList.remove('alert-light', 'alert-info');
            kutu.classList.add('alert-warning');
            document.getElementById('hesapAciklama').textContent = 'Fiyat değişti — güncel tutarları görmek için "Hesapla"ya basın.';
            odemeDurumunuGuncelle();
        }));

    // "Kalan" butonları: kalan tutarı ilgili kutuya ekler
    document.querySelectorAll('.btn-kalan').forEach(btn =>
        btn.addEventListener('click', function () {
            const kalan = yuvarla(hesapla().toplam - odenen());
            if (kalan <= 0) return;
            const hedef = document.getElementById(btn.dataset.hedef);
            hedef.value = yuvarla((parseFloat(hedef.value) || 0) + kalan).toFixed(2);
            odemeDurumunuGuncelle();
        }));

    document.querySelectorAll('.odeme-girdi').forEach(el =>
        el.addEventListener('input', odemeDurumunuGuncelle));

    // ══════════════════════════════════════════════
    //     CİHAZ YÖNÜ: her kulak için ayrı seri numaralı cihaz
    //     Çift → ikinci (sol kulak) listesi görünür, adet 2 olur.
    //     Aynı cihaz iki listede birden seçilemez.
    // ══════════════════════════════════════════════
    const yonKutusu     = document.getElementById('CihazYon');
    const adetKutusu    = document.getElementById('SatisAdet');
    const birinci       = document.getElementById('StokId');
    const ikinci        = document.getElementById('IkinciStokId');
    const ikinciAlan    = document.getElementById('ikinciCihazAlani');
    const birinciEtiket = document.getElementById('lblStokId');

    function ayniCihaziEngelle() {
        [[birinci, ikinci], [ikinci, birinci]].forEach(([kaynak, hedef]) => {
            Array.from(hedef.options).forEach(o => {
                o.disabled = o.value !== '' && o.value === kaynak.value;
            });
        });
    }

    function yonuUygula() {
        const cift = yonKutusu.value === 'Cift';
        ikinciAlan.style.display = cift ? '' : 'none';
        ikinci.required = cift;
        if (!cift) ikinci.value = '';
        // Etiket seçilen yöne göre: Sol → "Sol Kulak Cihazı", Sağ ve Çift → "Sağ Kulak Cihazı"
        birinciEtiket.textContent = yonKutusu.value === 'Sol' ? 'Sol Kulak Cihazı' : 'Sağ Kulak Cihazı';
        adetKutusu.value = cift ? 2 : 1;
        ayniCihaziEngelle();
    }

    yonKutusu.addEventListener('change', function () {
        yonuUygula();
        
        adetKutusu.dispatchEvent(new Event('input'));
    });
    birinci.addEventListener('change', ayniCihaziEngelle);
    ikinci.addEventListener('change', ayniCihaziEngelle);
    yonuUygula();

    odemeDurumunuGuncelle();
})();
