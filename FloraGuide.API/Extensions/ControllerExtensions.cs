using Microsoft.AspNetCore.Mvc;
using FloraGuide.API.Repositories.Interfaces;

namespace FloraGuide.API.Extensions;

public static class ControllerExtensions
{
    public static async Task<int?> GetUserIdFromFirebaseUidAsync(
        this ControllerBase controller,
        IUserRepository userRepository,
        string? firebaseUid)
    {
        if (string.IsNullOrWhiteSpace(firebaseUid))
            return null;

        var user = await userRepository.GetByFirebaseUidAsync(firebaseUid);
        return user?.Id;
    }
}
