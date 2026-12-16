using Microsoft.JSInterop;

namespace POS.Frontend.Services
{
    public class CommonFunctionsService(IJSRuntime js)
    {
        private readonly IJSRuntime _jsRuntime = js;

        public async Task JSConsole(string title, object obj = default!)
        {
            try
            {
                await _jsRuntime.InvokeVoidAsync("console.log", title + " => ", obj);
            }catch
            {

            }
        }
    }
}
