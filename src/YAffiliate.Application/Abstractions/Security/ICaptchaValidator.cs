namespace YAffiliate.Application.Abstractions.Security;

public interface ICaptchaValidator
{
    /// <summary>
    /// Captcha token'ının geçerli olup olmadığını doğrular.
    /// </summary>
    /// <param name="captchaToken">Frontend'den gelen captcha token</param>
    /// <param name="ipAddress">Kullanıcının IP adresi</param>
    /// <returns>Captcha geçerliyse true, değilse false</returns>
    Task<bool> ValidateAsync(string captchaToken, string ipAddress, CancellationToken ct = default);
}
