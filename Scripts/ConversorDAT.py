import sys
import pandas as pd
import os
from sqlalchemy import create_engine, text

# Configura la conexión a la base de datos
connection_string = "mssql+pyodbc://sa:Corpo2024*@92.204.132.91/ALDENWEB?driver=ODBC+Driver+17+for+SQL+Server"
engine = create_engine(connection_string)

# Ruta del archivo .dat que se recibe como argumento
dat_file_path = sys.argv[1]  # La ruta del archivo .dat se pasa como argumento al script

try:
    # Lee el archivo .dat sin usar la primera fila como encabezado
    df = pd.read_csv(dat_file_path, delimiter='\t', header=None)  # Cambia '\t' por el delimitador adecuado si es necesario

    # Elimina las últimas 4 columnas
    df = df.iloc[:, :-4]

    # Separa la columna 2 en fecha y hora
    df[['Fecha', 'Hora']] = df[1].str.split(expand=True)

    # Elimina la columna original que contenía fecha y hora
    df = df.drop(columns=[1])

    # Agrega 3 columnas al principio
    df.insert(0, 'ID', range(1, len(df) + 1))         # Columna con ID incremental
    df.insert(1, 'Tipo1', 'CORPORATIVO')              # Columna con valor 'CORPORATIVO'
    df.insert(2, 'Tipo2', 'CORPORATIVO')              # Columna con valor 'CORPORATIVO'

    # Asigna nombres de columnas adecuados (ajusta estos nombres según tu tabla en SQL Server)
    df.columns = ['ID', 'Empresa', 'Sucursal', 'Empleado', 'Fecha', 'Hora']

    # Convierte la columna 'Hora' a datetime especificando el formato esperado
    df['Hora'] = pd.to_datetime(df['Hora'], format='%H:%M:%S').dt.strftime('%H:%M:%S')

    # Trunca la tabla en la base de datos
    with engine.connect() as conn:
        conn.execute(text("TRUNCATE TABLE AsistenciaDetalle"))

    # Inserta los registros del DataFrame en la tabla
    df.to_sql('AsistenciaDetalle', con=engine, if_exists='append', index=False)

    print("Proceso completado con éxito.")

except Exception as e:
    print(f"Se ha producido un error: {e}")
