using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mapping.Models
{
    public class IbanHesapInputDto
    {
        public string HesapNo { get; set; }
        public string Iban { get; set; }
    }

    public class HeaderInputDto
    {
        public string? KurumKodu { get; set; }
        public string? SubeKodu { get; set; }
        public string? OdemeTarihi { get; set; }
        public string? AyKodu { get; set; }
        public string? DovizCinsi { get; set; }
        public string? ToplamKisi { get; set; }
        public string? ToplamMiktar { get; set; }
        public string? OdemeTuru { get; set; }
    }
}
