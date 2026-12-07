using JobTracker.Models;

namespace JobTracker.Services;

// STEP 8 - THE TOKEN SERVICE (contract)
// An interface is a contract: it says WHAT the service can do, not HOW.
// The controller only knows this contract, which keeps the controller small.
public interface ITokenService
{
    // Takes a user and returns a signed token plus the time it expires.
    (string Token, DateTime ExpiresAt) CreateToken(User user);
}