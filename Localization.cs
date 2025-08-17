using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace GravadoRadio
{
    // --- MÓDULO 2: GESTÃO DE IDIOMAS (ATUALIZADO) ---
    public static class Localization
    {
        private static Dictionary<string, string> Portuguese { get; set; } = new Dictionary<string, string>();
        private static Dictionary<string, string> English { get; set; } = new Dictionary<string, string>();
        private static Dictionary<string, string> Current { get; set; } = new Dictionary<string, string>();

        public static void Initialize()
        {
            // --- Traduções para Português (Brasil) ---
            Portuguese["login_title"] = "Engeradios - Acesso Restrito";
            Portuguese["login_user"] = "Usuário";
            Portuguese["login_password"] = "Senha";
            Portuguese["login_button"] = "ENTRAR";
            Portuguese["login_error_title"] = "Acesso Negado";
            Portuguese["login_error_message"] = "Usuário ou senha incorretos.";
            Portuguese["main_title"] = "Gravador Engeradios (Usuário: {0})";
            Portuguese["menu_file"] = "Arquivo";
            Portuguese["menu_theme"] = "Tema";
            Portuguese["theme_dark"] = "Escuro";
            Portuguese["theme_light"] = "Claro";
            Portuguese["menu_language"] = "Idioma";
            Portuguese["menu_exit"] = "Sair";
            Portuguese["menu_help"] = "Ajuda";
            Portuguese["menu_about"] = "Sobre";
            Portuguese["about_message"] = "Gravador de Rádio Engeradios v23.0\nDesenvolvido em C#.";
            Portuguese["tooltip_start"] = "Iniciar Monitoramento";
            Portuguese["tooltip_stop"] = "Parar Monitoramento";
            Portuguese["tooltip_manage_users"] = "Gerenciar Usuários";
            Portuguese["tooltip_settings"] = "Configurações";
            Portuguese["group_recordings"] = "Gravações Salvas";
            Portuguese["group_recording_details"] = "Detalhes da Gravação";
            Portuguese["group_markers"] = "Marcadores e Comentários";
            Portuguese["label_search"] = "Pesquisar:";
            Portuguese["label_comment"] = "Novo Comentário:";
            Portuguese["button_play"] = "Reproduzir";
            Portuguese["button_delete"] = "Excluir";
            Portuguese["button_add_marker"] = "Adicionar Marcador";
            Portuguese["button_export_report"] = "Exportar Relatório";
            Portuguese["status_ready"] = "Pronto";
            Portuguese["status_no_device"] = "ERRO: Nenhum dispositivo de gravação encontrado!";
            Portuguese["status_waiting"] = "Aguardando transmissão...";
            Portuguese["status_recording"] = "Gravando...";
            Portuguese["status_saved"] = "Gravação salva. Aguardando...";
            Portuguese["status_stopped"] = "Monitoramento parado.";
            Portuguese["status_playing"] = "Reproduzindo: {0}";
            Portuguese["col_date"] = "Data";
            Portuguese["col_time"] = "Hora";
            Portuguese["col_duration"] = "Duração";
            Portuguese["col_radio_id"] = "ID Rádio";
            Portuguese["col_marker_time"] = "Tempo";
            Portuguese["col_marker_comment"] = "Comentário";
            Portuguese["delete_confirm_title"] = "Confirmar Exclusão";
            Portuguese["delete_confirm_message"] = "Tem certeza que deseja excluir '{0}'?";
            Portuguese["delete_success"] = "Arquivo excluído.";
            Portuguese["report_success_title"] = "Sucesso";
            Portuguese["report_success_message"] = "Relatório exportado com sucesso para:\n{0}";
            Portuguese["report_error_title"] = "Erro ao Exportar";
            Portuguese["report_error_message"] = "Ocorreu um erro ao gerar o relatório.";
            Portuguese["user_management_title"] = "Gerenciamento de Usuários";
            Portuguese["tab_user_management"] = "Gerenciar Usuários";
            Portuguese["tab_activity_log"] = "Registro de Atividades";
            Portuguese["group_current_users"] = "Usuários Atuais";
            Portuguese["group_actions"] = "Ações";
            Portuguese["group_permissions"] = "Permissões";
            Portuguese["label_new_user"] = "Novo Usuário:";
            Portuguese["label_new_password"] = "Nova Senha:";
            Portuguese["button_add_user"] = "Adicionar Usuário";
            Portuguese["button_remove_user"] = "Remover Selecionado";
            Portuguese["permission_manage_users"] = "Gerenciar Usuários";
            Portuguese["permission_change_settings"] = "Alterar Configurações";
            Portuguese["permission_exit_app"] = "Sair do Aplicativo";
            Portuguese["permission_autostart"] = "Iniciar Gravação Automaticamente";
            Portuguese["user_add_success"] = "Usuário '{0}' adicionado com sucesso.";
            Portuguese["user_remove_success"] = "Usuário '{0}' removido com sucesso.";
            Portuguese["user_exists_error"] = "O usuário '{0}' já existe.";
            Portuguese["empty_fields_error"] = "Usuário e senha não podem estar vazios.";
            Portuguese["no_selection_error"] = "Por favor, selecione um usuário.";
            Portuguese["group_control_panel"] = "Painel de Controle";
            Portuguese["label_status"] = "Status:";
            Portuguese["label_disk_usage"] = "Uso do Disco:";
            Portuguese["label_device"] = "Dispositivo de Gravação:";
            Portuguese["label_sensitivity"] = "Sensibilidade (limiar de áudio):";
            Portuguese["label_silence"] = "Duração do Silêncio (segundos):";
            Portuguese["label_disk_limit"] = "Limite de Espaço em Disco:";
            Portuguese["label_enable_recycling"] = "Ativar Reciclagem Automática:";
            Portuguese["label_radio_service_type"] = "Tipo de Rádio (API):";
            Portuguese["settings_title"] = "Configurações";
            Portuguese["button_save"] = "Salvar";
            Portuguese["button_cancel"] = "Cancelar";
            Portuguese["settings_saved_title"] = "Sucesso";
            Portuguese["settings_saved_message"] = "Configurações salvas com sucesso!";
            Portuguese["notification_recycling_active"] = "A reciclagem automática de arquivos está ATIVA.";
            Portuguese["notification_disk_warning"] = "AVISO: O espaço em disco está chegando a 90% do limite. Ative a reciclagem ou libere espaço.";

            // --- Traduções para Inglês ---
            English["login_title"] = "Engeradios - Restricted Access";
            English["login_user"] = "User";
            English["login_password"] = "Password";
            English["login_button"] = "LOGIN";
            English["login_error_title"] = "Access Denied";
            English["login_error_message"] = "Incorrect user or password.";
            English["main_title"] = "Engeradios Recorder (User: {0})";
            English["menu_file"] = "File";
            English["menu_theme"] = "Theme";
            English["theme_dark"] = "Dark";
            English["theme_light"] = "Light";
            English["menu_language"] = "Language";
            English["menu_exit"] = "Exit";
            English["menu_help"] = "Help";
            English["menu_about"] = "About";
            English["about_message"] = "Engeradios Radio Recorder v23.0\nDeveloped in C#.";
            English["tooltip_start"] = "Start Monitoring";
            English["tooltip_stop"] = "Stop Monitoring";
            English["tooltip_manage_users"] = "Manage Users";
            English["tooltip_settings"] = "Settings";
            English["group_recordings"] = "Saved Recordings";
            English["group_recording_details"] = "Recording Details";
            English["group_markers"] = "Markers and Comments";
            English["label_search"] = "Search:";
            English["label_comment"] = "New Comment:";
            English["button_play"] = "Play";
            English["button_delete"] = "Delete";
            English["button_add_marker"] = "Add Marker";
            English["button_export_report"] = "Export Report";
            English["status_ready"] = "Ready";
            English["status_no_device"] = "ERROR: No recording device found!";
            English["status_waiting"] = "Waiting for transmission...";
            English["status_recording"] = "Recording...";
            English["status_saved"] = "Recording saved. Waiting...";
            English["status_stopped"] = "Monitoring stopped.";
            English["status_playing"] = "Playing: {0}";
            English["col_date"] = "Date";
            English["col_time"] = "Time";
            English["col_duration"] = "Duration";
            English["col_radio_id"] = "Radio ID";
            English["col_marker_time"] = "Time";
            English["col_marker_comment"] = "Comment";
            English["delete_confirm_title"] = "Confirm Deletion";
            English["delete_confirm_message"] = "Are you sure you want to delete '{0}'?";
            English["delete_success"] = "File deleted.";
            English["report_success_title"] = "Success";
            English["report_success_message"] = "Report successfully exported to:\n{0}";
            English["report_error_title"] = "Export Error";
            English["report_error_message"] = "An error occurred while generating the report.";
            English["user_management_title"] = "User Management";
            English["tab_user_management"] = "Manage Users";
            English["tab_activity_log"] = "Activity Log";
            English["group_current_users"] = "Current Users";
            English["group_actions"] = "Actions";
            English["group_permissions"] = "Permissions";
            English["label_new_user"] = "New User:";
            English["label_new_password"] = "New Password:";
            English["button_add_user"] = "Add User";
            English["button_remove_user"] = "Remove Selected";
            English["permission_manage_users"] = "Manage Users";
            English["permission_change_settings"] = "Change Settings";
            English["permission_exit_app"] = "Exit Application";
            English["permission_autostart"] = "Auto-Start Recording";
            English["user_add_success"] = "User '{0}' added successfully.";
            English["user_remove_success"] = "User '{0}' removed successfully.";
            English["user_exists_error"] = "User '{0}' already exists.";
            English["empty_fields_error"] = "User and password cannot be empty.";
            English["no_selection_error"] = "Please select a user.";
            English["group_control_panel"] = "Control Panel";
            English["label_status"] = "Status:";
            English["label_disk_usage"] = "Disk Usage:";
            English["label_device"] = "Recording Device:";
            English["label_sensitivity"] = "Sensitivity (audio threshold):";
            English["label_silence"] = "Silence Duration (seconds):";
            English["label_disk_limit"] = "Disk Space Limit:";
            English["label_enable_recycling"] = "Enable Automatic Recycling:";
            English["label_radio_service_type"] = "Radio Type (API):";
            English["settings_title"] = "Settings";
            English["button_save"] = "Save";
            English["button_cancel"] = "Cancel";
            English["settings_saved_title"] = "Success";
            English["settings_saved_message"] = "Settings saved successfully!";
            English["notification_recycling_active"] = "Automatic file recycling is ACTIVE.";
            English["notification_disk_warning"] = "WARNING: Disk space is over 90% full. Enable recycling or free up space.";

            string langCode = LoadLanguageSetting();
            SetLanguage(langCode);
        }

        public static void SetLanguage(string langCode)
        {
            Current = (langCode == "en-US") ? English : Portuguese;
            SaveLanguageSetting(langCode);
        }

        public static string Get(string key) => Current.ContainsKey(key) ? Current[key] : $"<{key}>";

        private static void SaveLanguageSetting(string langCode)
        {
            try
            {
                var config = File.Exists("config.json") ? JsonConvert.DeserializeObject<Dictionary<string, object>>(File.ReadAllText("config.json")) ?? new Dictionary<string, object>() : new Dictionary<string, object>();
                config["language"] = langCode;
                File.WriteAllText("config.json", JsonConvert.SerializeObject(config, Formatting.Indented));
            }
            catch (Exception ex) { Debug.WriteLine($"Error saving language setting: {ex.Message}"); }
        }

        private static string LoadLanguageSetting()
        {
            try
            {
                if (File.Exists("config.json"))
                {
                    var config = JsonConvert.DeserializeObject<Dictionary<string, object>>(File.ReadAllText("config.json"));
                    if (config != null && config.ContainsKey("language") && config["language"] != null)
                    {
                        return config["language"].ToString();
                    }
                }
            }
            catch (Exception ex) { Debug.WriteLine($"Error loading language setting: {ex.Message}"); }
            return "pt-BR";
        }
    }
}
