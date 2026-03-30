using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VACASIS_ALDEN.Models
{
    public class Usuarios
    {
        public string NumEmpleado { get; set; }
        public string Agencias { get; set; }
        public string Nombre { get; set; }
        public string Id_Empresa { get; set; }
        public string Correo { get; set; }
        public string CorreoE { get; set; }
        public string Contraseña { get; set; }
        public Rol IdRol { get; set; }
        public string Rol { get; set; }
        public string Puesto { get; set; }
        public string Perfil { get; set; }
        public string gusuario { get; set; }
        public string grol { get; set; }
        public string NSS { get; set; }
        public string CURP { get; set; }
        public string IdJefe  { get; set; }
        public string Nombre_Jefe { get; set; }
        public string RazonSocial { get; set; }
        public string Empresa { get; set; }
        public string Sucursal { get; set; }
        public string listaNombres { get; set; }
        public string Estatus { get; set; }
        public string Accs_Inv { get; set; }
        public string Accs_Asis { get; set; }
        public string Accs_Reser { get; set; }
        public string Accs_Fis { get; set; }
        public string Accs_BI { get; set; }
        public string Accs_Vaca { get; set; }
        public string Accs_Tickets { get; set; }
        public string Accs_PLD { get; set; }
        public string Accs_BP { get; set; }
        public string Accs_PP { get; set; }
        public string Accs_BT { get; set; }
        public string Accs_RConsj { get; set; }
        public string Accs_DGK { get; set; }
        public string Accs_PLP { get; set; }
        public string Accs_AdmUser { get; set; }
        public string Accs_CDF { get; set; }
        public string Accs_FUT { get; set; }

        public string Tipo { get; set; }


        public string Accs_ReAdm { get; set; }
        public string Accs_ReCom { get; set; }
        public string Accs_ReGes { get; set; }
        public string Accs_ReTI { get; set; }


        public string Accs_RDD { get; set; }
        public string Accs_PRE_PLD { get; set; }
        public string Accs_LIST_NEGRAS { get; set; }


        public string Accs_RCM { get; set; }
        public string Accs_RCD { get; set; }
        public string Accs_ERI { get; set; }
        public string Accs_ERH { get; set; }
        public string Accs_AVG { get; set; }
        public string Accs_GP { get; set; }
        public string Accs_CxCDA { get; set; }
        public string Accs_CxCMA { get; set; }
        public string Accs_CxCC { get; set; }
        public string Accs_CxPDA { get; set; }
        public string Accs_CxPMA { get; set; }
        public string Accs_CxPC { get; set; }
        public string Accs_RM { get; set; }
        public string Accs_IDA { get; set; }
        public string Accs_IDF { get; set; }
        public string Accs_NMA { get; set; }
        public string Accs_PAI { get; set; }
        public string Accs_II { get; set; }
        public string Accs_IPA { get; set; }
        public string Accs_LIC { get; set; }
        public string Accs_DG { get; set; }
        public string Accs_PPS { get; set; }
        public string Accs_LTC { get; set; }
        public string Accs_PLNN { get; set; }


        public string Accs_PRV { get; set; }
        public string Accs_BVD { get; set; }
        public string Accs_BVF { get; set; }
        public string Accs_DATA { get; set; }
        public string Accs_CC { get; set; }
        public string Accs_Comi { get; set; }
        public string Accs_Tools { get; set; }
        public string TipoAdicional { get; set; }

        public string Rep_CV { get; set; }
        public string Rep_VC { get; set; }



        public List<string> Sucursales { get; set; }
        public List<string> nombres_asistencia { get; set; }
        public List<string> nombres_lista { get; set; }
        public List<string> nombres_salas { get; set; }
        public List<string> Sucursaless { get; set; } // Cambié de string a List<string>



        public List<Tabla_VacacionesJefe> Tabla_VacacionesJefe { get; set; }
        public List<Tabla_VacacionesGH> Tabla_VacacionesGH { get; set; }
        public List<Tabla_VacacionesEmpleado> Tabla_VacacionesEmpleado { get; set; }
        public List<Tabla_VacacionesEmpleado> Tabla_VacacionesCorpo { get; set; }
        public List<Tabla_Inventario> Tabla_Inventario { get; set; }
        public List<Tabla_InventarioLap> Tabla_InventarioLap { get; set; }
        public List<Tabla_asistenciaControl> Tabla_asistenciaControl { get; set; }
        public List<Tabla_asistenciaControlJefe> Tabla_asistenciaControlJefe { get; set; }
        public List<Tabla_asistenciaControlGH> Tabla_asistenciaControlGH { get; set; }
        public List<Tabla_asistenciaControlCORPO> Tabla_asistenciaControlCORPO { get; set; }
        public List<Tabla_InventarioImpre> Tabla_InventarioImpre { get; set; }
        public List<Tabla_InventarioPC> Tabla_InventarioPC { get; set; }
        public List<Tabla_InventarioMoni> Tabla_InventarioMoni { get; set; }
        public List<Tabla_InventarioIp> Tabla_InventarioIp { get; set; }
        public List<Tabla_InventarioTab> Tabla_InventarioTab { get; set; }
        public List<Tabla_InventarioPant> Tabla_InventarioPant { get; set; }
        public List<Tabla_InventarioTel> Tabla_InventarioTel { get; set; }
        public List<Tabla_InventarioMulti> Tabla_InventarioMulti { get; set; }
        public List<Tabla_InventarioEtiq> Tabla_InventarioEtiq { get; set; }
        public List<Tabla_InventarioPro> Tabla_InventarioPro { get; set; }
        public List<Tabla_InventarioTran> Tabla_InventarioTran { get; set; }
        public List<Tabla_InventarioBas> Tabla_InventarioBas { get; set; }
        public List<Tabla_InventarioMou> Tabla_InventarioMou { get; set; }
        public List<Tabla_InventarioTec> Tabla_InventarioTec { get; set; }
        public List<Tabla_InventarioCJ> Tabla_InventarioCJ { get; set; }
        public List<Tabla_InventarioLd> Tabla_InventarioLd { get; set; }
        public List<Tabla_InventarioRP> Tabla_InventarioRP { get; set; }
        public List<Tabla_InventarioVW> Tabla_InventarioVW { get; set; }
        public List<Tabla_InventarioWT> Tabla_InventarioWT { get; set; }
        public List<Tabla_InventarioDM> Tabla_InventarioDM { get; set; }
        public List<Tabla_InventarioML> Tabla_InventarioML { get; set; }
        public List<Tabla_InventarioBC> Tabla_InventarioBC { get; set; }


        public List<Tabla_InventarioRT> Tabla_InventarioRT { get; set; }
        public List<Tabla_InventarioATV> Tabla_InventarioATV { get; set; }
        public List<Tabla_InventarioSV> Tabla_InventarioSV { get; set; }
        public List<Tabla_InventarioNS> Tabla_InventarioNS { get; set; }
        public List<Tabla_InventarioAP> Tabla_InventarioAP { get; set; }
        public List<Tabla_InventarioCH> Tabla_InventarioCH { get; set; }
        public List<Tabla_InventarioVCI> Tabla_InventarioVCI { get; set; }



        public List<Tabla_InventarioCMT> Tabla_InventarioCMT { get; set; }
        public List<Tabla_InventarioMD> Tabla_InventarioMD { get; set; }
        public List<Tabla_InventarioNB> Tabla_InventarioNB { get; set; }
        public List<Tabla_InventarioFT> Tabla_InventarioFT { get; set; }
        public List<Tabla_InventarioUPS> Tabla_InventarioUPS { get; set; }
        public List<Tabla_InventarioRDP> Tabla_InventarioRDP { get; set; }



        public List<Tabla_InventarioHUB> Tabla_InventarioHUB { get; set; }
        public List<Tabla_InventarioDD> Tabla_InventarioDD { get; set; }
        public List<Tabla_InventarioNC> Tabla_InventarioNC { get; set; }
        public List<Tabla_InventarioMTR> Tabla_InventarioMTR { get; set; }
        public List<Tabla_InventarioDVR> Tabla_InventarioDVR { get; set; }




        public List<Tabla_InventarioST> Tabla_InventarioST { get; set; }
        public List<Tabla_InventarioNUC> Tabla_InventarioNUC { get; set; }
        public List<Tabla_InventarioITR> Tabla_InventarioITR { get; set; }
        public List<Tabla_InventarioPP> Tabla_InventarioPP { get; set; }
        public List<Tabla_InventarioPY> Tabla_InventarioPY { get; set; }
        public List<Tabla_InventarioTR> Tabla_InventarioTR { get; set; }
        public List<Tabla_InventarioCam> Tabla_InventarioCam { get; set; }







        public List<string> Seriales { get; set; }
        public List<string> SerialesLap { get; set; }
        public List<string> SerialesImpresora { get; set; }
        public List<string> SerialesPC { get; set; }
        public List<string> SerialesMoni { get; set; }
        public List<string> SerialesIp { get; set; }
        public List<string> SerialesTab { get; set; }
        public List<string> SerialesPant { get; set; }
        public List<string> SerialesTel { get; set; }
        public List<string> SerialesMulti { get; set; }
        public List<string> SerialesEtiq { get; set; }
        public List<string> SerialesPro { get; set; }
        public List<string> SerialesTran { get; set; }
        public List<string> SerialesBas { get; set; }

        public List<string> SerialesMou { get; set; }
        public List<string> SerialesTec { get; set; }
        public List<string> SerialesCJ { get; set; }
        public List<string> SerialesLd { get; set; }
        public List<string> SerialesRP { get; set; }
        public List<string> SerialesVW { get; set; }
        public List<string> SerialesWT { get; set; }



        public List<string> SerialesBC { get; set; }
        public List<string> SerialesDM { get; set; }
        public List<string> SerialesML { get; set; }



        public List<string> SerialesRT { get; set; }
        public List<string> SerialesATV { get; set; }
        public List<string> SerialesSV { get; set; }
        public List<string> SerialesNS { get; set; }
        public List<string> SerialesAP { get; set; }
        public List<string> SerialesCH { get; set; }
        public List<string> SerialesVCI { get; set; }


        public List<string> SerialesCMT { get; set; }
        public List<string> SerialesMD { get; set; }
        public List<string> SerialesNB { get; set; }
        public List<string> SerialesFT { get; set; }
        public List<string> SerialesUPS { get; set; }
        public List<string> SerialesRDP { get; set; }


        public List<string> SerialesHUB { get; set; }
        public List<string> SerialesDD { get; set; }
        public List<string> SerialesNC { get; set; }
        public List<string> SerialesMTR { get; set; }
        public List<string> SerialesDVR { get; set; }


        public List<string> SerialesST { get; set; }
        public List<string> SerialesNUC { get; set; }
        public List<string> SerialesITR { get; set; }
        public List<string> SerialesPP { get; set; }
        public List<string> SerialesPY { get; set; }
        public List<string> SerialesTR { get; set; }
        public List<string> SerialesCam { get; set; }







        //Tabla HVacaciones
        public string Concepto { get; set; }
        public string NombreSoli { get; set; }
        public string Fecha { get; set; }
        public string FechaInicio { get; set; }
        public string FechaTermino { get; set; }
        public string Suman { get; set; }
        public string Restan { get; set; }
        public string Dias { get; set; }
        public string Vigencia { get; set; }
        public string Saldo { get; set; }
        public object HashContraseña { get; internal set; }
        public object Salt { get; internal set; }
    }

    public class Vacaciones {

        public string Saldo { get; set; }

    }

}