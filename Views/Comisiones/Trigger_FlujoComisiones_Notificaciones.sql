USE [AL_TOSatelite_rep]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

alter TRIGGER [dbo].[trg_FlujoComisiones_Pendiente]
ON [dbo].[FlujoComisiones]
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE 
        @VIN NVARCHAR(100),
        @Comisionista NVARCHAR(200),
        @Comision INT,
        @Estatus NVARCHAR(50),
        @FechaComision DATETIME,
        @NombreVendedor NVARCHAR(200),
        @Correo NVARCHAR(255),
        @Body NVARCHAR(MAX);

    -- 1️⃣ Obtener datos insertados con estatus PENDIENTE
    SELECT TOP 1
        @VIN = i.VIN,
        @Comisionista = i.COMISIONISTA,
        @Comision = i.COMISION,
        @Estatus = i.ESTATUS,
        @FechaComision = i.FECHA_COMI
    FROM INSERTED i
    WHERE i.ESTATUS = 'PENDIENTE';

    -- 2️⃣ Obtener el vendedor desde la vista Comisiones2
    SELECT TOP 1 @NombreVendedor = c.VENDEDOR
    FROM [dbo].[Comisiones2] c
    WHERE c.VIN = @VIN;

    -- 3️⃣ Buscar el correo en ALDENWEB
    SELECT TOP 1 @Correo = u.Correo
    FROM [ALDENWEB].[dbo].[USUARIOS] u
    WHERE u.Nombre = @NombreVendedor;

    -- 4️⃣ Si hay correo, generar el cuerpo HTML
    IF @Correo IS NOT NULL
    BEGIN
        SET @Body = N'
<html>
<head>
    <style>
        body { font-family: Arial, sans-serif; background-color: #f9f9f9; color: #333; line-height: 1.6; margin: 0; padding: 20px; }
        .email-container { max-width: 600px; margin: auto; background: #ffffff; padding: 20px; border-radius: 8px; box-shadow: 0 4px 8px rgba(0,0,0,0.1); }
        .header { background: linear-gradient(135deg, #2E86C1, #3498DB); color: #34495E; padding: 20px; border-radius: 8px 8px 0 0; text-align: center; font-size: 22px; font-weight: bold; display: flex; align-items: center; justify-content: center; }
        .header img { width: 45px; height: 45px; margin-right: 15px; filter: invert(100%) brightness(100%); }
        .content { padding: 25px; }
        .info-section { background: #f8f9fa; border-left: 4px solid #2E86C1; padding: 20px; margin: 20px 0; border-radius: 0 8px 8px 0; }
        .info-row { display: flex; justify-content: space-between; align-items: center; padding: 8px 0; border-bottom: 1px solid #e9ecef; }
        .info-row:last-child { border-bottom: none; }
        .info-label { font-weight: bold; color: #2E86C1; font-size: 14px; flex: 1; }
        .info-value { font-size: 14px; color: #333; flex: 2; text-align: right; }
        .status-badge { background: #F39C12; color: white; padding: 5px 12px; border-radius: 20px; font-size: 12px; font-weight: bold; text-transform: uppercase; }
        .commission-amount { font-size: 20px; font-weight: bold; color: #27AE60; }
        .footer { background: #34495E; color: white; padding: 15px; text-align: center; font-size: 12px; border-radius: 0 0 8px 8px; margin-top: 20px; }
        .greeting { font-size: 16px; margin-bottom: 15px; color: #2c3e50; font-weight: bold; text-align: center; }
        .message { font-size: 14px; color: #7f8c8d; margin: 15px 0; text-align: center; }
    </style>
</head>
<body>
    <div class="email-container">
        <div class="header">
            <img src="https://web.alden.mx/Imagenes/AldenIcono.png" alt="Alden Logo">
            Nueva Comisión Pendiente
        </div>
        
        <div class="content">
            <div class="greeting">
                Estimado/a ' + ISNULL(@NombreVendedor, 'Vendedor') + N',
            </div>
            
            <p>Se ha registrado una nueva comisión con estatus <strong>PENDIENTE</strong> a su nombre. A continuación los detalles:</p>
            
            <div class="info-section">
                <div class="info-row">
                    <span class="info-label">🚗 VIN:</span>
                    <span class="info-value">' + ISNULL(@VIN, 'N/A') + N'</span>
                </div>
                <div class="info-row">
                    <span class="info-label">💰 Comisión:</span>
                    <span class="info-value commission-amount">$' + CAST(@Comision AS NVARCHAR) + N'</span>
                </div>
                <div class="info-row">
                    <span class="info-label">📊 Estatus:</span>
                    <span class="info-value"><span class="status-badge">' + ISNULL(@Estatus, 'N/A') + N'</span></span>
                </div>
                <div class="info-row">
                    <span class="info-label">📅 Fecha:</span>
                    <span class="info-value">' + CONVERT(NVARCHAR, @FechaComision, 103) + N' ' + CONVERT(NVARCHAR, @FechaComision, 108) + N'</span>
                </div>
                <div class="info-row">
                    <span class="info-label">👨‍💼 Comisionista:</span>
                    <span class="info-value">' + ISNULL(@Comisionista, 'N/A') + N'</span>
                </div>
            </div>
            
            <div class="message">
                Por favor, revise el sistema para más detalles y tome las acciones necesarias.
            </div>
        </div>
        
        <div class="footer">
            <p>Este es un mensaje automático del sistema de comisiones ALDEN.</p>
            <p>Si necesita ayuda, contacte al equipo de soporte técnico.</p>
        </div>
    </div>
</body>
</html>';

        -- 5️⃣ Enviar correo
        EXEC msdb.dbo.sp_send_dbmail
            @profile_name = 'ALDEN',
            @recipients = 'kmartinez@alden.mx',--@Correo,
            @subject = 'Nueva Comisión Pendiente',
            @body = @Body,
            @body_format = 'HTML';
    END
END
GO

ALTER TABLE [dbo].[FlujoComisiones] ENABLE TRIGGER [trg_FlujoComisiones_Pendiente]
GO