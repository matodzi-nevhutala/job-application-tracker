// NOTE: "namespace JobTracker.Models;" with a semicolon is called a FILE-SCOPED namespace.
// It means the same as wrapping the whole file in { } braces, but with less indenting.
// It is the default style in modern .NET.
namespace JobTracker.Models;

// An ENUM is a fixed list of allowed values. A job application can only ever be
// in ONE of these stages, so an enum stops typos like "aplied" or "Interveiw".
// These five stages become the columns of the board in the frontend later.
public enum ApplicationStatus
{
    Wishlist,   // a job you want to apply for
    Applied,    // you have sent your application
    Interview,  // you have an interview lined up or done
    Offer,      // you received an offer
    Rejected    // it did not work out
}