namespace RequestsService.Api.Extensions
{
    public static class WebApplicationExtensions
    {
        public static WebApplication UseRequestPipeline(this WebApplication app)
        {
            #region 2. PIPELINE ESTANDAR WEB API CONTROLLERS

            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            else
            {
                // Manejo de errores y seguridad extra en produccion
                app.UseExceptionHandler("/error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            // CORS segun entorno
            app.UseCors(app.Environment.IsDevelopment()
                ? "RequestsService.Cors.Development"
                : "RequestsService.Cors.Production");

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();          

            return app;
            #endregion
        }
    }
}
