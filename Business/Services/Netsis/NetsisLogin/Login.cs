using System;
using System.Threading.Tasks;
using Core.Utilities.IoC;
using Core.Utilities.Results;
using Entities.Dtos.NetsisRest;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NetOpenX.Rest.Client;
using NetOpenX.Rest.Client.Model;


namespace Business.Services.Netsis.NetsisLogin;

public class Login
{
    private readonly NetsisLoginDto _getProperties;
    private readonly oAuth2 _oAuth2;

    public Login()
    {
        var configuration = ServiceTool.ServiceProvider.GetService<IConfiguration>();
        _getProperties = configuration.GetSection("NetsisProps").Get<NetsisLoginDto>();
        
        if (_getProperties == null)
        {
            throw new Exception("NetsisProps configuration bulunamadı! appsettings.json dosyasında NetsisProps bölümünü kontrol edin.");
        }
        
        if (string.IsNullOrWhiteSpace(_getProperties.EndPoint))
        {
            throw new Exception("NetsisProps.EndPoint değeri boş! appsettings.json dosyasını kontrol edin.");
        }
        
        _oAuth2 = new oAuth2(_getProperties.EndPoint);
    }

    public async Task<IDataResult<oAuth2>> GetToken()
    {
        try
        {
            await _oAuth2.LoginAsync(new JLogin
            {
                DbType = JNVTTipi.vtMSSQL,
                DbName = _getProperties.Database,
                DbUser = _getProperties.DbUser,
                DbPassword = _getProperties.DbPassword,
                NetsisUser = _getProperties.NetsisUser,
                NetsisPassword = _getProperties.NetsisPassword,
                BranchCode = 0
            });
        }
        catch (Exception ex)
        {
            var errorMessage = $"Netsis Login bağlantı hatası: {ex.Message}";
            if (ex.InnerException != null)
            {
                errorMessage += $" | Inner Exception: {ex.InnerException.Message}";
            }
            throw new Exception(errorMessage);
        }

        if (!_oAuth2.oAuth2loginResult.IsSuccessStatusCode)
        {
            var statusCode = _oAuth2.oAuth2loginResult.StatusCode;
            var errorMessage = $"Netsis Login Hatası - StatusCode: {(int)statusCode} ({statusCode}), EndPoint: {_getProperties.EndPoint}, Database: {_getProperties.Database}, User: {_getProperties.NetsisUser}";
            
            throw new Exception(errorMessage);
        }

        return new SuccessDataResult<oAuth2>(_oAuth2);
    }

    public async Task LogoutAsync()
    {
        if (!string.IsNullOrWhiteSpace(_oAuth2.AccessToken))
            await _oAuth2.LogOutAsync();
    }
}