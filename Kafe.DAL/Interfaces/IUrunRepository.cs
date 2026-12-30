using System.Collections.Generic;
using Kafe.Entities;

namespace Kafe.DAL.Interfaces
{
    // Urun (Icecek / Yiyecek) ve recete veritabani islemleri icin sozlesme
    public interface IUrunRepository
    {
        List<urun> TumunuGetir();
        bool Ekle(urun yeniUrun);
        bool FiyatGuncelle(int id, decimal yeniFiyat);
        bool Sil(int id);
    }
}