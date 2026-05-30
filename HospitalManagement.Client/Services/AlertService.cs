using Microsoft.JSInterop;

namespace HospitalManagement.Client.Services
{
    public class AlertService
    {
        private readonly IJSRuntime _js;

        public AlertService(IJSRuntime js)
        {
            _js = js;
        }

        public async Task SuccessAsync(string title, string message)
            => await _js.InvokeVoidAsync("showAlert", "success", title, message);

        public async Task ErrorAsync(string title, string message)
            => await _js.InvokeVoidAsync("showAlert", "error", title, message);

        public async Task WarningAsync(string title, string message)
            => await _js.InvokeVoidAsync("showAlert", "warning", title, message);

        public async Task InfoAsync(string title, string message)
            => await _js.InvokeVoidAsync("showAlert", "info", title, message);
    }
}
