using System.Collections.Generic;
using Kafe.Entities;

namespace Kafe.DAL.Interfaces
{
    // Hammadde veritabani islemleri icin sozlesme (Interface)
    public interface IHammaddeRepository
    {
        List<hammadde> TumunuGetir();
        hammadde IdIleGetir(int id);
        bool Ekle(hammadde yeniHammadde);
        bool StokGuncelle(int id, double yeniStok);
        bool Sil(int id);
    }
}