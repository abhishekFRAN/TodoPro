using MongoDB.Driver;
using TodoPro.Api.Models;

namespace TodoPro.Api.Services;

public sealed class RefreshTokenService
{
    private readonly IMongoCollection<RefreshToken> _tokens;

    public RefreshTokenService(IMongoDatabase database)
    {
        _tokens = database.GetCollection<RefreshToken>(
            "RefreshTokens"
        );
    }

    public async Task CreateAsync(RefreshToken token)
    {
        await _tokens.InsertOneAsync(token);
    }

    public Task<RefreshToken?> FindAsync(string hash)
    {
        return _tokens
            .Find(x => x.TokenHash == hash)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> RotateAsync(
        string oldHash,
        RefreshToken replacement)
    {
        var now = DateTime.UtcNow;

        var filter = Builders<RefreshToken>.Filter.And(
            Builders<RefreshToken>.Filter.Eq(
                x => x.TokenHash, oldHash),
            Builders<RefreshToken>.Filter.Eq(
                x => x.RevokedAtUtc, null),
            Builders<RefreshToken>.Filter.Gt(
                x => x.ExpiresAtUtc, now)
        );

        var update = Builders<RefreshToken>.Update
            .Set(x => x.RevokedAtUtc, now)
            .Set(x => x.ReplacedByTokenHash,
                replacement.TokenHash);

        var result = await _tokens.UpdateOneAsync(
            filter,
            update
        );

        if (result.ModifiedCount != 1)
            return false;

        await _tokens.InsertOneAsync(replacement);

        return true;
    }

    public async Task RevokeFamilyAsync(string familyId)
    {
        var filter = Builders<RefreshToken>.Filter.And(
            Builders<RefreshToken>.Filter.Eq(
                x => x.FamilyId, familyId),
            Builders<RefreshToken>.Filter.Eq(
                x => x.RevokedAtUtc, null)
        );

        var update = Builders<RefreshToken>.Update
            .Set(x => x.RevokedAtUtc, DateTime.UtcNow);

        await _tokens.UpdateManyAsync(filter, update);
    }

    public async Task RevokeAllForUserAsync(string userId)
    {
        var filter = Builders<RefreshToken>.Filter.And(
            Builders<RefreshToken>.Filter.Eq(
                x => x.UserId, userId),
            Builders<RefreshToken>.Filter.Eq(
                x => x.RevokedAtUtc, null)
        );

        var update = Builders<RefreshToken>.Update
            .Set(x => x.RevokedAtUtc, DateTime.UtcNow);

        await _tokens.UpdateManyAsync(filter, update);
    }
}
