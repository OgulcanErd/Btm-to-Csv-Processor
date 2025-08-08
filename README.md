\# BTM Map CSV Exporter



Bu proje, \*\*BTM Map\*\* içerisinde tanımlı olan parametreler ve değişkenleri kod içinde tanımlayarak, aynı mapteki gibi functoid'lere aktarır ve özel formatta \*\*CSV çıktısı\*\* oluşturur.  

Projenin backend kısmı \*\*.NET Core 3.1\*\*, frontend kısmı ise \*\*Angular 15\*\* ile geliştirilmiştir.



---



\## Proje Hakkında



BTM Map içinde yer alan parametre ve değişkenler, kod içinde model olarak tanımlanmıştır.  

Bu parametreler, iş mantığı çerçevesinde belirli \*\*functoid\*\* yapılarıyla işlenir ve sonuçta özel bir formatta CSV dosyasına dönüştürülür.  



Bu sayede BTM Map üzerinde tanımlanan iş akışları, kod tarafında net ve okunabilir bir şekilde yönetilir ve çıktı olarak kolayca kullanılabilen CSV formatı elde edilir.



---



\## Teknolojiler



\- Backend: \[.NET Core 3.1](https://dotnet.microsoft.com/en-us/download/dotnet/3.1)  

\- Frontend: \[Angular 15](https://angular.io/)  

\- Repository yapısı:  

&nbsp; - `/backend` — .NET Core API ve iş mantığı  

&nbsp; - `/frontend` — Angular uygulaması  



---



\## Özellikler



\- BTM Map’te tanımlı parametrelerin kod içinde birebir karşılığı  

\- Parametrelerin ve değişkenlerin functoid zinciri içerisinde işlenmesi  

\- Özel formatta, kolay analiz edilebilir CSV dosyası üretimi  

\- Ayrı backend ve frontend katmanları ile modüler yapı  

\- Dependency Injection ve Strategy pattern kullanılarak esnek ve genişletilebilir mimari  



---



\## Kullanım



1\. Backend ve frontend projelerini kendi klasörlerinde çalıştırın.  

2\. Backend API, parametreleri alıp işleyerek CSV formatında çıktı üretir.  

3\. Frontend, kullanıcı arayüzü olarak çıktıların gösterimi ve yönetimini sağlar.  

4\. Gerektiğinde parametreler ve functoid zincirleri kolayca güncellenebilir.



---



\## Proje Yapısı





