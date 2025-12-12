using System.Collections.Generic;
using System.Threading.Tasks;
using Entities.Dtos;
using Microsoft.Extensions.Configuration;
using OneSignalApi.Api;
using OneSignalApi.Model;
using static Core.Enums.Platform;

namespace Business.Services;

public class OnesignalManager
{
    private OneSignal _oneSignal;

    public OnesignalManager(IConfiguration configuration)
    {
        _oneSignal = configuration.GetSection("OneSignal").Get<OneSignal>();
    }

    private DefaultApi Instance(Core.Enums.Platform platform)
    {
        var appInstance = new DefaultApi(new OneSignalApi.Client.Configuration
        {
            BasePath = _oneSignal.BasePath,
            AccessToken = _oneSignal.Android.ApiKey
        });
        return appInstance;
    }


    private Notification CreateNotificationInstance(string content, string heading, object data)
    {
        var notification = new Notification(appId: _oneSignal.Android.AppId
        )
        {
            Contents = new StringMap(en: content),
            Headings = new StringMap(en: heading),
            TargetChannel = Notification.TargetChannelEnum.Push,
            Data = data
        };


        notification.IncludedSegments = new List<string>() { "All" };
        return notification;
    }


    public async Task<CreateNotificationSuccessResponse> SendNoti(
        string heading, string content, object data)
    {
        var instance = Instance(Android);


        var noti = CreateNotificationInstance(content, heading, data);

        var response = await instance.CreateNotificationAsync(noti);


        return response;
    }

    //
    // public async Task<CreateNotificationSuccessResponse> SendNotiWiaExternalUserId(Platform platform,
    //     string heading, string content, object data, string externalUserIds)
    // {
    //     var instance = platform == IOS
    //         ? Instance(IOS)
    //         : Instance(Android);
    //
    //
    //     var noti = platform == IOS
    //         ? CreateNotificationInstance(IOS, content, heading, data, [externalUserIds])
    //         : CreateNotificationInstance(Android, content, heading, data, [externalUserIds]);
    //
    //     var response = await instance.CreateNotificationAsync(noti);
    //
    //
    //     return response;
    // }

    // public async Task<List<CreateNotificationSuccessResponse>> SendNotiWiaExternalUserIds(
    //     string heading, string content, object data, List<OneSignalExternalUserDto> externalUserIds)
    // {
    //     var androidInstance = Instance(Android);
    //     var iosInstance = Instance(IOS);
    //
    //     var iosIds = externalUserIds.Where(x => x.Platform == IOS).Select(x => x.ExternalUserId).ToList();
    //     var androidIds = externalUserIds.Where(x => x.Platform == Android).Select(x => x.ExternalUserId).ToList();
    //
    //
    //     var androidNoti = CreateNotificationInstance(Android, content, heading, data, androidIds);
    //     var iosNoti = CreateNotificationInstance(IOS, content, heading, data, iosIds);
    //
    //
    //     var androidResponse = await androidInstance.CreateNotificationAsync(androidNoti);
    //     var iosResponse = await iosInstance.CreateNotificationAsync(iosNoti);
    //
    //
    //     return [androidResponse, iosResponse];
    // }
}