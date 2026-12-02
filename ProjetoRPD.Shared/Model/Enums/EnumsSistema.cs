using System.ComponentModel.DataAnnotations;

namespace ProjetoRPD.Shared.Model.Enums
{
    public class EnumsSistema
    {
        public enum RoleUsuarioEnum
        {
            Paciente = 0,
            Psicologo = 1
        }
        public enum EmocaoEnum
        {
            [Display(Name = "Alegria")]
            Alegria = 1,

            [Display(Name = "Tristeza")]
            Tristeza = 2,

            [Display(Name = "Medo")]
            Medo = 3,

            [Display(Name = "Raiva")]
            Raiva = 4,

            [Display(Name = "Nojo")]
            Nojo = 5,

            [Display(Name = "Surpresa")]
            Surpresa = 6,

            [Display(Name = "Amor")]
            Amor = 7,

            [Display(Name = "Culpa")]
            Culpa = 8,

            [Display(Name = "Vergonha")]
            Vergonha = 9,

            [Display(Name = "Orgulho")]
            Orgulho = 10,

            [Display(Name = "Inveja")]
            Inveja = 11,

            [Display(Name = "Ciúme")]
            Ciume = 12,

            [Display(Name = "Ansiedade")]
            Ansiedade = 13,

            [Display(Name = "Gratidão")]
            Gratidao = 14,

            [Display(Name = "Compaixão")]
            Compaixao = 15,

            [Display(Name = "Confiança")]
            Confianca = 16,

            [Display(Name = "Esperança")]
            Esperanca = 17,

            [Display(Name = "Frustração")]
            Frustracao = 18,

            [Display(Name = "Desprezo")]
            Desprezo = 19,

            [Display(Name = "Saudade")]
            Saudade = 20
        }
        public enum TipoFomeEnum
        {
            [Display(Name = "Fome dos olhos", Description = "Desejo de comer que vem ao olhar a comida, mesmo que não haja nenhuma vontade anterior. Ex.: ver uma vitrine de doces numa cafeteria.")]
            Olhos = 1,

            [Display(Name = "Fome do olfato", Description = "Sentir o cheiro de algo e ser despertado a ponto de querer comê-lo. Ex.: um pão de queijo que acabou de sair do forno.")]
            Olfato = 2,

            [Display(Name = "Fome do ouvido", Description = "O barulho produzido pelo alimento desperta a vontade de comê-lo. Ex.: o crocante da pipoca no cinema.")]
            Ouvido = 3,

            [Display(Name = "Fome da boca", Description = "Vontade de sentir algum sabor na língua, seja ele doce, salgado, amargo ou ácido. Ex.: uma vontade inusitada de comer algo no meio da tarde.")]
            Boca = 4,

            [Display(Name = "Fome da mente", Description = "Priorizar o pensar e as informações sobre nutrição, ao invés de focar no alimento, no sentir. Ex.: tomar um café para ficar alerta ou cortar o carboidrato do jantar.")]
            Mente = 5,

            [Display(Name = "Fome do toque", Description = "A necessidade está em sentir a textura do alimento nas mãos ou na boca. Ex.: a cremosidade de um pudim ou a maciez de um bolo.")]
            Toque = 6,

            [Display(Name = "Fome do estômago (física)", Description = "Acontece de forma gradativa. Pode ser percebida pelo ruído do estômago depois de algumas horas vazio, irritabilidade, dor de cabeça e falta de energia.")]
            Estomago = 7,

            [Display(Name = "Fome do coração (emocional)", Description = "Vontade de comer certos alimentos ligada a lembranças da infância ou a emoções e sentimentos. Ex.: um bolo de fubá que remete à casa da vó.")]
            Coracao = 8
        }
    }
}
