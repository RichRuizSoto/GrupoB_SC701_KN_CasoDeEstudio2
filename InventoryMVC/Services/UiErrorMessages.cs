namespace InventoryMVC.Services;

public static class UiErrorMessages
{
    public static string From(Exception exception)
    {
        return exception switch
        {
            ApiException apiException => apiException.Message,
            TaskCanceledException => "La API no respondió a tiempo.",
            HttpRequestException => "No se pudo conectar con la API. Verifique que esté en ejecución.",
            _ => "Ocurrió un error."
        };
    }
}
