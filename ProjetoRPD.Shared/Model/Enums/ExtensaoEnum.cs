using System.ComponentModel.DataAnnotations;

namespace ProjetoRPD.Shared.Model.Enums
{
    public static class ExtensaoEnum
    {
        public static string ObterNomeDisplay(this Enum valorEnum)
        {
            var campo = valorEnum.GetType().GetField(valorEnum.ToString());
            if (campo == null) return valorEnum.ToString();
            var atributo = (DisplayAttribute)Attribute.GetCustomAttribute(campo, typeof(DisplayAttribute));
            return atributo == null ? valorEnum.ToString() : atributo.Name;
        }

        public static string ObterDescricaoDisplay(this Enum valorEnum)
        {
            var campo = valorEnum.GetType().GetField(valorEnum.ToString());
            if (campo == null) return "";
            var atributo = (DisplayAttribute)Attribute.GetCustomAttribute(campo, typeof(DisplayAttribute));
            return atributo?.Description ?? "";
        }
    }
}

