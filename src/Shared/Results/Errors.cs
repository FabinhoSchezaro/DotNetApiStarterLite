namespace Shared.Results;

public static class Errors
{
    public static class Products
    {
        public static readonly Error NotFound = new("Products.NotFound", "Product not found");
    }

    public static class Login
    {
        public static readonly Error InvalidCredentials = new("Login.InvalidCredentials", "Invalid credentials");
    }
}
