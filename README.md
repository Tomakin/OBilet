# oBilet MVC Case

## Neden bu mimari?
- **Sunucu tarafli oturum (ISession):** oBilet `session-id` ve `device-id` her kullaniciya ozel olmalidir. Bu degerleri kullanici tarafinda tutmak hem guvenlik hem de tutarlilik acisindan risklidir. Bu nedenle `GetSession` sadece sunucu tarafinda cagrilir ve degerler `ISession` icinde saklanir.
- **IHttpClientFactory (typed client):** Tanimli bir `ObiletClient` uzerinden tek noktadan base URL, header ve JSON ayarlari yonetilir. Bu, baglanti reuse, timeout ve test edilebilirlik saglar.
- **localStorage:** Son arama (kalkis/varis/tarih) tekrar ziyaretlerde geri yuklenmelidir. Bu veri UI odakli oldugu icin tarayici tarafinda saklanmasi uygundur.
- **DeviceType konfigurasyonu:** Testlerde 1/6/7 ayni sonucu verdi. Yine de deger `appsettings.json` uzerinden degistirilebilir, varsayilan 1'dir.

## Calistirma
```bash
dotnet restore
dotnet run
```

## Yapilandirma
`appsettings.json` icindeki `Obilet` bolumu:
- `BaseUrl`, `AuthHeaderValue`, `Language`
- `DeviceType`
- `ConnectionIp`, `ConnectionPort`
- `BrowserName`, `BrowserVersion`
