using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IronPython.Hosting;

namespace Client_Desktop
{
    public class PythonExecutionResult { public bool Success; public string Output; public string Error; public string ResultBase64; }

    public static class PythonExecutor
    {
        public static PythonExecutionResult ExecuteScript(string script)
        {
            try
            {
                var engine = Python.CreateEngine();
                var scope = engine.CreateScope();


                var stream = new MemoryStream();
                var sw = new StreamWriter(stream);
                sw.AutoFlush = true;
                engine.Runtime.IO.SetOutput(stream, sw);

                engine.Execute(script, scope);

                if (scope.ContainsVariable("main"))
                {
                    dynamic main = scope.GetVariable("main");
                    dynamic res = main();
                    var text = res?.ToString() ?? "";
                    var bytes = System.Text.Encoding.UTF8.GetBytes(text);
                    var base64 = Convert.ToBase64String(bytes);
                    return new PythonExecutionResult { Success = true, Output = text, ResultBase64 = base64 };
                }
                else
                {
                    stream.Position = 0;
                    var sr = new StreamReader(stream);
                    var printed = sr.ReadToEnd();
                    var base64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(printed));
                    return new PythonExecutionResult { Success = true, Output = printed, ResultBase64 = base64 };
                }
            }
            catch (Exception ex)
            {
                return new PythonExecutionResult { Success = false, Error = ex.ToString() };
            }
        }
    }
}
