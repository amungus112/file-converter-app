using BatchConversion.App.Models;

namespace BatchConversion.App.Services;

public interface IUserSettingsService
{
    UserSettings Load();

    void Save(UserSettings settings);
}
