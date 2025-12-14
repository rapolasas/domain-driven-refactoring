using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Before.Features.Loans.CheckOutBook;
using Before.Features.Loans.ReturnBook;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Before
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                    var foo = typeof(CheckOutBookService);
                    var bar = typeof(ReturnBookService);
                    var f = nameof(CheckOutBookService.CheckOut);
                    var g = nameof(ReturnBookService.Return);
                });
    }
}
