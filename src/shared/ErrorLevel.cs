/*
 * Wow Arbonne Ascent Development MMORPG Server
 * Copyright (C) 2007-2027 WAAD Team <https://arbonne.games-rpg.net/>
 *
 * From original Ascent MMORPG Server, 2005-2008, which doesn't exist anymore.
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU Affero General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU Affero General Public License for more details.
 *
 * You should have received a copy of the GNU Affero General Public License
 * along with this program.  If not, see <http://www.gnu.org/licenses/>.
 *
 */

using System;

namespace WaadShared;

public static class AccountCache
{
    public const string L_N_ACCOUNT = "[AccountMgr] Rechargement des comptes...";
    public const string L_N_ACCOUNT_F = "[AccountMgr] {0} comptes trouvés.";
    public const string L_E_ACCOUNT_F = "[AccountMgr] Le compte n'a pas été trouvé.";
    public const string L_E_ACCOUNT_V = "[AccountMgr] Le compte {0} n'a pas pu être vérifié.";
    public const string L_E_ACCOUNT_SL = "[AccountMgr] Le Salt du compte {0} n'a pas été trouvé.";
    public const string L_W_ACCOUNT_F = ">> Suppression d'un compte en double {0} [{1}]...\n";
    public const string L_D_ACCOUNT_B = "[AccountMgr] Le ban du compte {0} a expiré.";
    public const string L_D_ACCOUNT_M = "[AccountMgr] La mise en silence du compte {0} a expiré.";
    public const string L_P_ACCOUNT_I = "[AccountMgr] IP ban \"{0}\" non indiqué. Supposition /32";
    public const string L_P_ACCOUNT_I_1 = "[AccountMgr] IP ban \"{0}\" ne peut être analysé. Ignore";
    public const string L_E_ACCOUNT_S = "[AccountMgr] Fermeture du socket en raison de l'expiration du ping.\n";
    public const string L_E_ACCOUNT_S_1 = "[AccountMgr] Socket déconnecté : {0} en raison d'une IP qui n'est plus allouée.\n";
    public const string L_E_ACCOUNT_S_2 = "Le nom du compte est null ou vide.";
    public const string L_E_ACCOUNT_S_3 = "Le compte n'a pas été trouvé dans la base de données.";
}

public static class AuthSocket
{
    public const string L_N_AUTHSOCK = "[AuthChallenge] Réception Ok ({0} octets)";
    public const string L_N_AUTHSOCK_1 = "[AuthChallenge] Reconnexion. ({0} octets reçus)";
    public const string L_N_AUTHSOCK_2 = "Commande inconnue {0}";
    public const string L_D_AUTHSOCK_1 = "Transfert accepté";
    public const string L_D_AUTHSOCK_2 = "Reprise du transfert";
    public const string L_D_AUTHSOCK_C = "[AuthChallenge] Déconnexion.";
    public const string L_D_AUTHSOCK_C_0 = "[AuthChallenge] Réception d'une demande d'authentification.";
    public const string L_D_AUTHSOCK_C_1 = "[AuthChallenge] Réception terminée.";
    public const string L_D_AUTHSOCK_C_2 = "Patch {0}{1} sélectionné pour le client.";
    public const string L_D_AUTHSOCK_C_3 = "[AuthChallenge] Nom du compte: \"{0}\"";
    public const string L_D_AUTHSOCK_C_4 = "[AuthChallenge] Compte invalide.";
    public const string L_D_AUTHSOCK_C_5 = "[AuthChallenge] Etat du compte : Banni définitivement = {0}";
    public const string L_D_AUTHSOCK_C_6 = "[AuthChallenge] Le SALT n'est pas valide";
    public const string L_D_AUTHSOCK_C_7 = "[AuthChallenge] La vérification est incorrecte";
    public const string L_D_AUTHSOCK_C_8 = "[AuthChallenge] Trame Ok.";
    public const string L_D_AUTHSOCK_C_9 = "[AuthChallenge] Nom du compte: \"{0}\"";
    public const string L_D_AUTHSOCK_C_10 = "[AuthChallenge] Etat du compte : Banni = {0}";
    public const string L_D_AUTHSOCK_P = "[AuthLogonProof] les valeurs M1 ne correspondent pas.";
    public const string L_D_AUTHSOCK_P_1 = "[AuthLogonProof] Initialisation du Patch-Job";
    public const string L_D_AUTHSOCK_P_2 = "[AuthLogonProof] Intercalation et vérification de preuve...";
    public const string L_D_AUTHSOCK_P_3 = "[AuthLogonProof] Identification réussie.";
    public const string L_N_AUTHSOCK_P = "# Nom du compte!\n";
}

public static class AutoPatcher
{
    public const string L_N_AUTPATCH = "Chargement des patches...";
    public const string L_N_AUTPATCH_1 = "Patch trouvé pour b{0} locale `{1}`.";
}

public static class LogonConsole
{
    public const string L_N_LOGONCON = "Fichier de configuration rechargé...";
    public const string L_N_LOGONCON_1 = "Attente de la fin du processus de la console....\n";
    public const string L_N_LOGONCON_2 = "Arrêt de la Console.\n";
    public const string L_N_LOGONCON_3 = "Démarrage de la Console";
    public const string L_N_LOGONCON_4 = "Console: Commande inconnue (utiliser \"help\" pour l'aide).\n";
    public const string L_N_LOGONCON_5 = "Console: --------aide--------";
    public const string L_N_LOGONCON_6 = "   help, ?: affiche ce texte";
    public const string L_N_LOGONCON_7 = "   reload: recharge les comptes";
    public const string L_N_LOGONCON_8 = "   shutdown: ferme le Serveur de logon (optionnel: shutdown 10 pour un délai de 10 secondes)";
    public const string L_N_LOGONCON_9 = "Les Threads de la console ne sont plus en cours d'exécution ou sont déjà arrêtés.";
    public const string L_N_LOGONCON_10 = "   monitor: affiche les métriques des ressources utilisées par le serveur.";
}

public static class LogonCommServer
{
    public const string L_N_LOGCOMSE = "Connection au serveur pour {0}:{1} refusée, IP non autorisée.\n";
    public const string L_N_LOGCOMSE_0 = "Nouvelle Connection au serveur sur l'adresse Ip : {0}";
    public const string L_N_LOGCOMSE_1 = "Réception un paquet inconnu par le LogonServer : {0}\n";
    public const string L_N_LOGCOMSE_2 = "Enregistrement du royaume `{0}` sous l'ID {1}.";
    public const string L_N_LOGCOMSE_3 = "Demande d'identification de {0}, resultat {1}.";
    public const string L_N_LOGCOMSE_4 = "Échec de la décompression du mapping.\n";
    public const string L_N_LOGCOMSE_5 = "Info: Royaume numéro {0}, Comptes : {1}\n";
    public const string L_N_LOGCOMSE_6 = "Clef: ";
    public const string L_D_LOGCOMSE_L = "[LogonCommServer] Testing console login: {0}\n";
    public const string L_E_LOGCOMSE_L_1 = "Demande de modification de la base de données {0} refusée pour {1} !\n";
    public const string L_E_LOGCOMSE = "La taille du paquet dépasse la taille maximum autorisée. Déconnexion.";
    public const string L_E_LOGCOMSE_R = "[RemoteConsole] Player {0} Flag: {1} , Connection non permise !\n";
    public const string L_E_LOGCOMSE_BUILD_MISMATCH = "Realm '{0}' refusé : révision incorrecte (realm r{1} / logon r{2}).";
}

public static class Main
{
    public const string L_N_MAIN = "Les paramètres de connexion à la base de données Logon sont invalides.";
    public const string L_N_MAIN_1 = "Le fichier de configuration ne peut pas être chargé.";
    public const string L_W_MAIN_2 = "IP: {0} ne peut être analysée et sera donc ignorée";
    public const string L_N_MAIN_3 = "Vérification de la configuration: {0}";
    public const string L_N_MAIN_4 = "  Passée sans erreurs.";
    public const string L_N_MAIN_5 = "  Une ou plusieurs erreurs ont été rencontrées.";
    public const string L_N_MAIN_6 = "Directive die interceptée. Vous devez effacer die et die2 de votre fichier de configuration avant de continuer.";
    public const string L_N_MAIN_7 = "Appuyer sur les touches <Ctrl + C> pour permettre l'arrêt du serveur en toute sécurité.";
    public const string L_N_MAIN_8 = "Chargement de la configuration...";
    public const string L_N_MAIN_9 = "Démarrage...";
    public const string L_N_MAIN_10 = "Pré-chargement des comptes...";
    public const string L_N_MAIN_11 = "{0} comptes chargés et prêts.";
    public const string L_N_MAIN_12 = "Succès ! Prêt pour les connexions";
    public const string L_N_MAIN_12_A = "CTRL+C détecté, arrêt du serveur...";
    public const string L_N_MAIN_13 = "Fermeture...";
    public const string L_N_MAIN_14 = "Fermeture de la base de données en cours...";
    public const string L_N_MAIN_15 = "Arrêt du serveur";
    public const string L_E_MAIN = "Échec de l'initialisation de la base de données LogonServer";
    public const string L_W_MAIN_AI = "Désactivé, aucun contrôle ne sera fait....";
    public const string L_W_MAIN_AI_1 = "Activé";
    public const string R_N_MAIN_CONSOLE_THREAD_STARTED = "Thread de console local démarré.";
    public const string R_N_CONLIS_OPENING = "Ouverture de la console à distance...";
    public const string R_W_CONLIS_NOT_STARTED = "Console à distance non démarrée ou désactivée.";
    public const string R_W_MAIN_SKIPPING_PERMISSIONS_RELOAD = "Skipping 5-minute permissions reload: previous run still in progress.";
    public const string R_E_MAIN_PERMISSIONS_RELOAD_FAILED = "5-minute permissions reload failed: {0}";
    public const string R_W_MAIN_SKIPPING_HEAVY_MAINTENANCE = "Skipping 5-minute heavy maintenance: previous run still in progress.";
    public const string R_E_MAIN_HEAVY_MAINTENANCE_FAILED = "5-minute heavy maintenance failed: {0}";
    public const string R_D_MAIN_HEAVY_MAINTENANCE_COMPLETED = "5-minute heavy maintenance completed in {0} ms.";
}

public static class WorldMain
{
    public const string W_N_MAIN_CONFIG_VALID = "Fichier de configuration valide.";
    public const string W_S_MAIN_REALM_CONNECTION_ESTABLISHED = "Connexion au serveur de Royaume(s) établie.";
    public const string W_N_MAIN_REALM_CONNECTION_CLOSING = "Fermeture de la connexion au serveur de Royaume(s)...";
    public const string W_S_MAIN_REALM_CONNECTION_CLOSED = "Connexion au serveur de Royaume(s) fermée.";
    public const string W_N_MAIN_CONSOLE_THREAD_STARTED = "Thread de console local démarré.";
    public const string W_N_MAIN_RELEASING_SINGLETONS = "Libération des instances singleton...";
    public const string W_S_MAIN_SINGLETONS_RELEASED = "Instances singleton libérées.";
    public const string W_N_MAIN_SHUTDOWN_COMPLETED = "Arrêt terminé proprement.";
    public const string W_N_MAIN_GOODBYE = "Au revoir !";
    public const string W_W_MAIN_HEAVY_MAINTENANCE_IN_PROGRESS = "Maintenance lourde 5 minutes déjà en cours, saut...";
    public const string W_E_MAIN_HEAVY_MAINTENANCE_FAILED = "Échec de la maintenance lourde 5 minutes : {0}";
    public const string W_D_MAIN_HEAVY_MAINTENANCE_COMPLETED = "Maintenance lourde 5 minutes terminée en {0} ms.";
}

public static class PlayerMessages
{
    public const string W_E_PLAYER_CHAR_DB_UNAVAILABLE = "Base Character indisponible, chargement du joueur {0} annulé.";
    public const string W_E_PLAYER_LOAD_EXCEPTION = "Exception lors du chargement du joueur {0}: {1}";
    public const string W_E_PLAYER_LOGIN_FAILED_GUID_NOT_FOUND = "Requête de connexion échouée, guid {0} introuvable (ou renommage forcé en attente).";
    public const string W_W_PLAYER_WRONG_ACCOUNT = "Le compte {0} a tenté de charger le personnage {1} appartenant au compte {2}.";
    public const string W_N_PLAYER_BANNED = "Le joueur {0} est banni.";
    public const string W_E_PLAYER_INVALID_RACE_CLASS = "guid {0}: combinaison race {1} / classe {2} invalide.";
    public const string W_S_PLAYER_LOADED = "Joueur {0} ({1}) chargé: niveau {2}, race {3}, classe {4}, carte {5} ({6}, {7}, {8}).";
    public const string W_D_PLAYER_SPECIALIZATION_OUT_OF_RANGE_TALENTS = "Spécialisation hors limites [{0}] pour le joueur {1} dans playertalents.";
    public const string W_D_PLAYER_SPECIALIZATION_OUT_OF_RANGE_GLYPHS = "Spécialisation hors limites [{0}] pour le joueur {1} dans playerglyphs.";
    public const string W_E_PLAYER_INVALID_COOLDOWN_TYPE = "({0} - {1}) Type de cooldown invalide {2}.";
    public const string W_E_PLAYER_CREATE_FAILED = "Echec de création du joueur {0}: {1}";
    public const string W_E_PLAYER_SAVE_REFUSED_NOT_LOADED = "Sauvegarde refusée pour {0}: personnage non chargé.";
    public const string W_W_PLAYER_QUESTLOG_INCOMPLETE_ROW = "Ligne questlog incomplète pour le joueur {0}.";
    public const string W_W_PLAYER_QUESTLOG_INVALID_ROW = "Ligne questlog invalide pour le joueur {0}: quête {1}, slot {2}.";
}

public static class WorldSessionMessages
{
    public const string W_E_WORLDSESS_DELAYED_DISCONNECT_SAVE_FAILED = "Deconnexion differee: sauvegarde echouee pour le joueur {0}.";
    public const string W_E_WORLDSESS_OUT_OF_RANGE_OPCODE = "Opcode hors limites 0x{0:X4}, session {1}.";
    public const string W_W_WORLDSESS_NO_HANDLER = "Aucun gestionnaire pour le paquet {0} (0x{1:X4}), session {2}.";
    public const string W_W_WORLDSESS_IGNORED_PACKET = "Paquet {0} (0x{1:X4}) ignoré: joueur non connecté, session {2}.";
    public const string W_D_WORLDSESS_PROCESSING_PACKET = "Traitement du paquet {0} (0x{1:X4}) pour la session {2}.";
    public const string W_E_WORLDSESS_MALFORMED_PACKET = "Paquet mal formé {0} (0x{1:X4}), session {2}: {3}";
    public const string W_E_WORLDSESS_EXCEPTION_IN_HANDLER = "Exception dans le gestionnaire du paquet {0} (0x{1:X4}), session {2}: {3}";
}

public static class Channel
{
    public const string R_N_CHANNEL = "'{0}', vous devez être au niveau {1} pour parler dans ce canal.";
}

public static class ChannelHandler
{
    public const string R_N_CHANHAN = "Problème de connexion. Annulation de la requête en cours";
    public const string R_D_CHANHAN = "{0}, canal numéro : {1}";
}

public static class ChatHandler
{
    public const string ALERT_MESSAGE = "Votre message a été bloqué.";
    public const string ALERT_MESSAGE_1 = "Votre message contient des éléments interdits.";
    public const string PLAYER_NOT_FOUND = "Joueur {0} introuvable";
    public const string MUTED_MESSAGE = "Vous êtes muet à cause d'un modérateur.";
    public const string MUTED_TIME_LEFT = "Vous pourrez de nouveau parler dans {0} secondes.";
    public const string REPLY_MESSAGE = "Ce MJ n'a aucun ticket ouvert de votre part et n'a pas reçu votre requête. S'il vous plaît, soumettez une nouvelle demande de ticket si vous deviez parler à un MJ. Ceci est un message automatique.";
    public const string R_E_CHARHAN_COM = "Taille de paquet invalide : {0} octets (attendu {1} octets). Déconnexion.";
    public const string R_E_CHARHAN_COM_1 = "Erreur lors de la lecture du paquet : {0}";
    public const string R_D_CHATHAN = "Type de message non géré : {0}, Langue : {1}, Message : {2}";
    public const string R_D_CHATHAN_1 = "Langue invalide : {0}";
}

public static class CharacterHandler
{
    public const string R_E_CHARHAN_COM = "Taille de paquet invalide : {0} octets (attendu {1} octets). Déconnexion.";
    public const string R_E_CHARHAN_COM_1 = "Erreur lors de la lecture du GUID : {0} -> Déconnexion.";
    public const string R_D_CHARHAN_COM = "Tentative de connexion du personnage avec le GUID : {0}";
    public const string R_W_CHARHAN_COM = "Le personnage avec le GUID {0} est déjà connecté.";
    public const string R_W_CHARHAN_CC_1 = "Id de compte {0} de session invalide";
    public const string R_E_CHARHAN_PL = "Le personnage n'existe pas dans la base de données !";
    public const string R_E_CHARHAN_PL_1 = "L'instance a été supprimée ou n'est plus valide. Tentative de reconnexion à la Map {0}";
    public const string R_E_CHARHAN_PL_2 = "Échec de la reconnexion à la Map {0}. Instance non trouvée.";
    public const string R_E_CHARHAN_PL_3 = "Échec de la reconnexion à la Map {0}. Pas d'information.";
    public const string R_E_CHARHAN_PL_4 = "Aucune instance trouvée. Tentative de reconnexion en cours";
    public const string R_E_CHARHAN_PL_5 = "Le serveur de 'Monde' est hors ligne !";
    public const string R_E_CHARHAN_PL_6 = "Le GUID du personnage dans la base de données {0} ne correspond pas au GUID envoyé {1}. Tentative de connexion suspecte.";
    public const string R_E_CHARHAN_PL_7 = "L'instance pour la carte {0} n'existe plus ou n'a pas de serveur valide. Tentative de récupération...";
    public const string R_E_CHARHAN_PL_8 = "Impossible de trouver un serveur valide pour la carte de récupération {0}.";
    public const string R_E_CHARHAN_PL_9 = "Impossible de trouver une instance valide pour la carte de récupération {0}.";
    public const string R_E_CHARHAN_PL_10 = "Aucune information de carte de récupération trouvée pour la carte {0}.";
    public const string R_E_CHARHAN_PL_11 = "Impossible de créer le joueur pour le GUID {0}.";
    public const string R_W_CHARHAN_PL = "Le personnage {0} est banni.";
    public const string R_D_CHARHAN_PL = "Le personnage {0} (GUID: {1}) s'est connecté avec succès sur la carte {2}.";
    public const string R_E_CHARHAN_BR = "AccountId du joueur ({0}) non trouvé dans la table BlizzRequirements <- Reportez ceci aux développeurs.";
    public const string R_N_CHARHAN_BR = "Limite DK atteinte pour le compte {0} !";
    public const string R_N_CHARHAN_BR_1 = "Le niveau 55 est requis pour créer un DK sur le compte{0}";
    public const string R_E_CHARHAN_CC = "Il n'y a pas de serveur de 'Monde' en ligne pour la création du personnage";
    public const string R_E_CHARHAN_CC_1 = "Id de compte {0} de session invalide";
    public const string R_D_CHARHAN_CD = "OpCode reçu : {0}";
    public const string R_D_CHARHAN_CD_1 = "GUID du personnage : {0}";
    public const string R_D_CHARHAN_CD_2 = "AccountId du personnage : {0}";
    public const string R_D_CHARHAN_CD_3 = "AccountId de la session : {0}";
    public const string R_D_CHARHAN_CD_4 = "Références du personnage : {0}";
    public const string R_W_CHARHAN_CD = "Le personnage avec le GUID {0} n'existe pas ou n'appartient pas au compte {1}";
    public const string R_W_CHARHAN_CD_1 = "Impossible de supprimer {0} : le personnage est le chef de la Guilde.";
    public const string R_W_CHARHAN_CD_2 = "Impossible de supprimer {0} : le personnage est le meneur de l'équipe.";
    public const string R_W_CHARHAN_CD_3 = "Aucune instance disponible pour la suppression du personnage.";
    public const string R_W_CHARHAN_CD_4 = "Erreur lors de la suppression des données du personnage {0} : ";
    public const string R_W_CHARHAN_CD_5 = "Le personnage n'existe pas dans le serveur de 'Monde'";
    public const string R_E_CHARHAN_CR = "Erreur lors du renommage du personnage {0} : {1}";
    public const string R_W_CHARHAN_CR = "Personnage {0} non trouvé ou n'appartient pas au compte {1}.";
    public const string R_W_CHARHAN_CR_1 = "Le Nom {0} invalide (erreur : {1}).";
    public const string R_W_CHARHAN_CR_2 = "Le nom {0} est interdit !";
    public const string R_W_CHARHAN_CR_3 = "Le nom {0} est déjà utilisé.";
    public const string R_W_CHARHAN_CR_4 = "Nom vide ou null. Déconnexion.";
    public const string R_D_CHARHAN_CR = "OpCode reçu : {0}";
    public const string R_D_CHARHAN_CR_1 = "GUID du personnage : {0}";
    public const string R_D_CHARHAN_CR_2 = "Nouveau nom proposé : {0}";
    public const string R_N_CHARHAN_CR = "Personnage {0} renommé en {1} avec succès.";
    public const string R_W_CHARHAN_UA = "ATTENTION: Accountdata > 8. La mise à jour de ({0}) a été demandée par le compte {1} ({2}) !";
    public const string R_W_CHARHAN_UA_1 = "ATTENTION: Échec de la décompression des données du compte {0} pour {1}.";
    public const string R_W_CHARHAN_UA_2 = "ATTENTION: La décompression a généré une erreur inconnue: {0:X}, des données du compte {1} pour {2}. ÉCHEC.";
    public const string R_N_CHARHAN_UA = "WORLD: Décompression réussie des données du compte {0} pour {1} et mise à jour de la matrice de stockage.";
    public const string R_E_CHARHAN_UA = "Erreur lors de la décompression des données : {0}. Paquet ignoré.";
    public const string R_E_CHARHAN_UA_1 = "Erreur lors de la lecture de l'ID du paquet : {0}. Paquet ignoré.";
    public const string R_E_CHARHAN_UA_2 = "ID de slot invalide : {0}. Paquet ignoré.";
    public const string R_E_CHARHAN_UA_3 = "Erreur lors de la lecture du timestamp : {0}. Paquet ignoré.";
    public const string R_E_CHARHAN_UA_4 = "Erreur lors de la lecture de la taille des données : {0}. Paquet ignoré.";
    public const string R_E_CHARHAN_UA_5 = "Effacement des données du slot {0} pour le compte {1}.";
    public const string R_E_CHARHAN_UA_6 = "Taille des données trop grande : {0} octets. Paquet ignoré.";
    public const string R_E_CHARHAN_UA_7 = "Taille des données trop grande pour le champ BLOB : {0} octets. Paquet ignoré.";
    public const string R_E_CHARHAN_UA_8 = "Aucune donnée compressée trouvée dans le paquet. Paquet ignoré.";
    public const string R_E_CHARHAN_UA_9 = "Erreur lors de la lecture des données compressées : {0}. Paquet ignoré.";
    public const string R_E_CHARHAN_UA_10 = "Données de compte rejetées (slot {0}, compte {1}) : {2}. Paquet ignoré.";
    public const string R_E_CHARHAN_UA_11 = "Erreur lors de la sauvegarde des données : {0}.";
    public const string R_D_CHARHAN_UA = "Mise à jour des données du slot {0} pour le compte {1} (taille : {2} octets).";
    public const string R_E_CHARHAN_RA = "Erreur lors de la lecture de l'ID du slot : {0}. Déconnexion.";
    public const string R_E_CHARHAN_RA_1 = "ID de slot invalide  : {0}. Déconnexion.";
    public const string R_E_CHARHAN_RA_2 = "Erreur lors de l'envoi du paquet : {0}.";
    public const string R_W_CHARHAN_RA = "Erreur lors de la compression des données : {0}. Envoi des données non compressées.";
    public const string R_D_CHARHAN_RA = "Données du slot {0} envoyées au client pour le compte {1}.";
    public const string R_D_CHARHAN_ITEM_ENTRY_NOT_FOUND = "Item entry {0} not found in ItemPrototypeStorage for guid={1} slot={2}";
}

public static class QueryHandler
{
    public const string R_E_QUERHAN_IT = "WORLD: Objet inconnu : id {0:X8}";
    public const string R_E_QUERHAN_IT_1 = "Objet inconnu";
    public const string R_D_QUERHAN = "[Session] Réception de CMSG_NAME_QUERY pour: {0}";
}

public static class Session
{
    public const string R_W_SESSION_HANDLERS_INITIALIZED = "Les handlers de session sont déjà initialisés, réinitialisation ignorée.";
    public const string R_E_SESSION = "Erreur Fatale: Packet en erreur (NULL)";
    public const string R_E_SESSION_1 = "[Session] : Réception d'un paquet hors limite avec l'opcode {0} ({1:X4})";
    public const string R_D_SESSION = "[Session] : Traitement de l'Opcode par le RealmServeur {0} ({1:X4})";
    public const string R_D_SESSION_1 = "[Session] : Traitement envoyé au WorldServer";
    public const string R_D_SESSION_2 = "[Session] : Réception d'un paquet non géré avec l'opcode: {0} ({1:X4})";
    public const string R_S_SESSION_HANDLERS_INITIALIZED = "Les gestionnaires de session ont été initialisés ({0} opcodes).";
    public const string R_E_SESSION_EXCEPTION_HANDLER = "Exception dans le gestionnaire pour l'opcode {0} (0x{1:X}) : {2}";
    public const string R_E_SESSION_EXCEPTION_FORWARDING = "Exception lors du transfert du paquet vers le serveur monde/cluster : {0}";
}

public static class WorldSocket
{
    public const string R_W_WRDSOCK = "ATTENTION: Tentative d'envoi d'un paquet de {0} octets (trop volumineux) à un socket. Le code d'opération (OPCODE) était: {1} ({2:X3}).\n";
    public const string R_W_WRDSOCK_1 = "ATTENTION: Problème dans la réception du paquet. Tentative de récupération.\n";
    public const string R_E_WRDSOCK = "Erreur dans la réception du paquet";
    public const string R_E_WRDSOCK_1 = "Erreur dans AUTH_SESSION : {0}";
    public const string R_E_WRDSOCK_2 = "Echec dans la création de la session !";
    public const string R_E_WRDSOCK_3 = "m_session est null. Le chargement ne peut pas continuer";
    public const string R_E_WRDSOCK_4 = "Erreur de chargement de l'addon : {0}";
    public const string R_E_WRDSOCK_5 = "UpdateQueuedPackets : erreur de socket lors du nettoyage de la file d'attente, suppression de la file d'attente";
    public const string R_D_WRDSOCK = "Il y a une permission forcée pour le compte No. {0} ({1})";
    public const string R_D_WRDSOCK_1 = "[WorldSocket] : Réception de l'Opcode: {0:X4}";
    public const string R_D_WRDSOCK_2 = "[WorldSocket] : OnReadPacket {0:X4}";
    public const string R_D_WRDSOCK_3 = "Taille de paquet invalide";
    public const string R_D_WRDSOCK_3_1 = "Échec de la décompression ou incompatibilité de taille des données d'addon.";
    public const string R_D_WRDSOCK_4 = "Section d'Addon Ok";
    public const string R_D_WRDSOCK_5 = "UpdateQueuedPackets : la mémoire tampon est toujours pleine, le traitement de la file d'attente est suspendu";    
    public const string R_N_WRDSOCK = "Réception des informations du compte: `{0}` - Session ID {1} (Requête {2})";
    public const string R_N_WRDSOCK_1 = "{0} depuis {1}:{2} [{3}ms]";
    public const string R_N_WRDSOCK_2 = "Socket fermé en raison d'un paquet ping incomplet.";
    public const string R_N_WRDSOCK_AUTH_SESSION_RECEIVED = "HandleAuthSession: Received auth session packet with size {0}";
    public const string R_E_WRDSOCK_SESSION_RESPONSE_MISMATCH = "Session response request mismatch: expected={0}, received={1}";
    public const string R_E_WRDSOCK_LOGON_SESSION_FAILED = "Logon session request failed: error={0}, authPacketPresent={1}";
    public const string R_E_WRDSOCK_WOW_AUTH_DIGEST_MISMATCH = "WoW auth digest mismatch for account={0}, accountId={1}";
    public const string R_E_WRDSOCK_UPDATE_QUEUE_POSITION_ERROR = "UpdateQueuePosition error: {0}";
    public const string R_E_WRDSOCK_HANDLE_PING_ERROR = "HandlePing error: {0}";
    public const string R_D_WRDSOCK_SENDADDONINFO_INVALID_POS = "SendAddonInfoPacket: invalid pos ({0}) >= source.Size ({1})";
    public const string R_D_WRDSOCK_PING_PACKET_TOO_SMALL = "Ping packet too small";
    public const string R_D_WRDSOCK_NAGLE_STATUS = "Nagle {0} (latency: {1}ms)";
    public const string R_D_WRDSOCK_ONREAD_OPCODE = "OnRead: Opcode={0}";
    public const string R_D_WRDSOCK_NON_AUTH_PACKET_BEFORE_AUTH = "OnRead: Received non-auth packet {0} before authentication";
}

public static class ConsoleCommands
{
    public const string R_N_CONCMD_I = "Informations sur le serveur: \r\n";
    public const string R_N_CONCMD_I_1 = "Révision du Core: Waad {0} r{1}/{2}-{3}-{4}\r\n(https://arbonne.games-rpg.net)\r\n";
    public const string R_N_CONCMD_I_2 = "Serveur en ligne depuis: {0}\r\n";
    public const string R_N_CONCMD_I_3 = "Joueurs en ligne: {0} ({1} GMs, {2} en attente)\r\n";
    public const string R_N_CONCMD_I_4 = "Joueurs Alliance en lignes: {0}\r\n";
    public const string R_N_CONCMD_I_5 = "Joueurs Hordre en lignes: {0}\r\n";
    public const string R_N_CONCMD_I_6 = "Nombre de Threads actifs: {0}\r\n";
    public const string R_N_CONCMD_I_7 = "Nombre de Threads libres: {0}\r\n";
    public const string R_N_CONCMD_I_8 = "Latence moyenne: {0:F3}ms\r\n";
    public const string R_N_CONCMD_I_9 = "Taille du cache SQL (World): {0} requêtes retardées\r\n";
    public const string R_N_CONCMD_I_10 = "Taille du cache SQL (Character): {0} requêtes retardées\r\n";
    public const string R_N_CONCMD_G = "Les GMs suivants sont connectés sur le serveur : \r\n";
    public const string R_N_CONCMD_J = "Les joueurs suivants sont connectés sur le serveur : \r\n";
    public const string R_N_CONCMD_N = "Nom";
    public const string R_N_CONCMD_P = "Permissions";
    public const string R_N_CONCMD_L = "Latence";
    public const string R_N_CONCMD_LVL = "Niveau";
    public const string R_N_CONCMD_W = "Commande disponible dans la console du World uniquement !";
    public const string R_N_CONCMD_PL = "Ne trouve pas le joueur, {0}.\r\n";
    public const string R_N_CONCMD_PL_1 = "Le joueur {0} a été renvoyé.\r\n";
    public const string R_N_CONCMD_S = "Arrêt initié.\r\n";
    public const string R_N_CONCMD_S_1 = "Arrêt annulé.\r\n";
    public const string R_N_CONCMD_A = "Le compte '{0}' a été banni {1}{2}. Les changements seront effectifs avec le prochain cycle de rechargement.\r\n";
    public const string R_N_CONCMD_A_1 = "jusqu'à ";
    public const string R_N_CONCMD_A_2 = "pour toujours";
    public const string R_N_CONCMD_A_3 = "Le compte '{0}' a été débanni.\r\n";
    public const string R_N_CONCMD_A_4 = "Compte créé.\r\n";
    public const string R_N_CONCMD_A_5 = "Erreur rencontrée lors de la création de compte. Veuillez vérifier les informations entrées.\r\n";
    public const string R_N_CONCMD_A_6 = "Le compte {0} n'existe pas.\r\n";
    public const string R_N_CONCMD_PW = "Les mots de passe ne correspondent pas.\r\n";
    public const string R_N_CONCMD_PW_1 = "Mot de passe réinitialisé.\r\n";
    public const string R_N_CONCMD_PC = "Joueur non trouvé.\r\n";
    public const string R_N_CONCMD_PC_1 = "Joueur: {0}\r\n";
    public const string R_N_CONCMD_PC_2 = "Race: {0}\r\n";
    public const string R_N_CONCMD_PC_3 = "Classe: {0}\r\n";
    public const string R_N_CONCMD_PC_4 = "IP: {0}\r\n";
    public const string R_N_CONCMD_PC_5 = "déconnectée";
    public const string R_N_CONCMD_PC_6 = "Niveau: {0}\r\n";
    public const string R_N_CONCMD_PC_7 = "Compte: {0}\r\n";
    public const string R_N_CONCMD_RC = "Fichier Config ré-analysé\r\n";
    public const string R_E_CONCMD_ERROR_SAVING = "Erreur lors de la sauvegarde : {0}";
    public const string R_S_CONCMD_BACKUP_SUCCESS = "Sauvegarde effectuée avec succès dans {0}.";
    public const string R_E_CONCMD_ERROR_SAVING_PLAYER = "Erreur lors de la sauvegarde du joueur {0} : {1}";
    public const string R_S_CONCMD_SAVE_SUCCESS = "Sauvegarde de {0} joueurs en ligne en {1} ms.";
    public const string R_E_CONCMD_INVALID_SESSION = "Session non valide pour le joueur {0}.";
    public const string R_E_CONCMD_CANNOT_DISCONNECT = "Impossible de déconnecter le joueur {0} : socket non valide.";
}

public static class ConsoleListener
{
    public const string R_N_CONLIS_P = "Mot de passe: ";
    public const string R_N_CONLIS_P_1 = "\r\nTentative d'authentification. Veuillez patienter.\r\n";
    public const string R_N_CONLIS_P_2 = "Abandon";
    public const string R_N_CONLIS_L = "Bienvenue sur la console d'administration à distance WAAD.\r\n";
    public const string R_N_CONLIS_L_1 = "Veuillez vous authentifier avant de continuer. \r\n\r\n";
    public const string R_N_CONLIS_L_2 = "login: ";
    public const string R_N_CONLIS_A = "Échec de l'authentification.\r\n\r\n";
    public const string R_N_CONLIS_A_1 = "Utilisateur `{0}` authentifié.\r\n\r\n";
    public const string R_N_CONLIS_A_2 = "Taper ? pour la liste des commandes, quit pour mettre fin à la session.\r\n";
    public const string R_N_CONLIS_I = "Affiche le message dans toutes les boîtes de dialogue du client.";
    public const string R_N_CONLIS_I_1 = "Bannissement du compte x pour une durée de y.";
    public const string R_N_CONLIS_I_2 = "Crée un compte.";
    public const string R_N_CONLIS_I_3 = "Ré-initialisation du mot de passe du compte.";
    public const string R_N_CONLIS_I_4 = "Sauvegarde du personnage dans la base de données.";
    public const string R_N_CONLIS_I_5 = "Annule un arrêt en attente.";
    public const string R_N_CONLIS_I_6 = "Donne des informations sur le temps d'exécution du serveur.";
    public const string R_N_CONLIS_I_7 = "Montre les GMs en ligne.";
    public const string R_N_CONLIS_I_8 = "Renvoie le joueur x pour la raison y";
    public const string R_N_CONLIS_I_9 = "Voir le message du jour (MOTD)";
    public const string R_N_CONLIS_I_10 = "Définir un nouveau message du jour (MOTD)";
    public const string R_N_CONLIS_I_11 = "Montre les joueurs en ligne.";
    public const string R_N_CONLIS_I_12 = "Montre les informations d'un joueur.";
    public const string R_N_CONLIS_I_13 = "Arrête le serveur avec un délai optionnel en secondes.";
    public const string R_N_CONLIS_I_14 = "Recharge le fichier de configuration.";
    public const string R_N_CONLIS_I_15 = "Dé-bannissement du compte x.";
    public const string R_N_CONLIS_I_16 = "Affiche le message dans tous les canaux du client.";
    public const string R_N_CONLIS_I_17 = "Chuchote un message à quelqu'un de la console.";
    public const string R_N_CONLIS_I_18 = "[!]Erreur ! '{0}' utilise une syntaxe incorrecte. La bonne syntaxe est: '{1}'.\r\n\r\n";
    public const string R_N_CONLIS_I_19 = "[!]Erreur ! La commande '{0}' n'existe pas. Taper '?' ou 'help' pour obtenir la liste des commandes.\r\n\r\n";
    public const string R_W_CONLIS_CONFIG_NOT_FOUND = "Fichier de configuration non trouvé : {0}";
    public const string R_N_CONLIS_REMOTE_DISABLED = "Remote console is disabled in config.";
}
public static class ConsoleThread
{
    public const string R_E_CONTHR_EXCEPTION_CONSOLE_THREAD = "Exception dans le thread de console : {0}";
    public const string R_E_CONTHR_ERROR_WRITING_CONSOLE = "Erreur lors de l'écriture dans la console : {0}";
    public const string R_N_CONTHR_EXITING = "Console thread exiting";
}
public static class LogonCommClient
{
    public const string R_E_LOGCOMCLT_1 = "Réception d'un paquet inconnu : {0}\n";
    public const string R_E_LOGCOMCLT_2 = "Abandon de la connexion due à la déconnexion du serveur de Logon.\n";
    public const string R_E_LOGCOMCLT_3 = "Échec de l'authentification !";
    public const string R_E_LOGCOMCLT_4 = "Erreur d'enregistrement du realm '{0}' (id={1}) : code erreur {2}";
    public const string R_E_LOGCOMCLT_5 = "deflateInit: Échec.";
    public const string R_E_LOGCOMCLT_6 = "deflate: Échec.";
    public const string R_E_LOGCOMCLT_7 = "deflate: Échec. N'a pas mis fin au flux";
    public const string R_E_LOGCOMCLT_8 = "deflateEnd: Échec.";
    public const string R_W_LOGCOMCLT = "Taille du paquet invalide.\n";
    public const string R_N_LOGCOMCLT = "\n        >> Le serveur de Royaume(s) `{0}` est enregistré sous l'id ";
    public const string R_N_LOGCOMCLT_1 = "A pris {0} msec pour construire la liste de la cartographie des personnages pour le royaume {1}";
    public const string R_D_LOGCOMCLT = ">> Latence du Serveur de Logon: {0} ms";
    public const string R_D_LOGCOMCLT_ONREAD = "OnRead démarré : use_crypto={0}, bufferSize={1}";
    public const string R_D_LOGCOMCLT_HEADERBYTES = "Octets d'en-tête : {0}";
    public const string R_D_LOGCOMCLT_PARSED = "Analyse : payloadSize={0}, opcode=0x{1:X4}";
    public const string R_E_LOGCOMCLT_PAYLOAD_TOO_LARGE = "Taille de charge utile {0} trop grande, déconnexion.";
    public const string R_D_LOGCOMCLT_AUTH_RESULT = "Résultat de l'authentification : {0}";
    public const string R_D_LOGCOMCLT_PING_SENT_DIRECTLY = "PING sent directly (no buffer).";    
}

public static class LogonCommHandler
{
    public const string R_N_LOGCOMHAN = "\n >> Chargement des définitions des serveurs de Royaume(s) et de Logon... \n";
    public const string R_N_LOGCOMHAN_COUNT = "{0} servers, {1} realms.\n";
    public const string R_N_LOGCOMHAN_1 = " >> Tentative de connexion à tous les serveurs de Logon... \n";
    public const string R_N_LOGCOMHAN_2 = "	>> Connexion à `{0}` sur `{1}:{2}`...";
    public const string R_N_LOGCOMHAN_3 = "        >> Authentification...\n";
    public const string R_N_LOGCOMHAN_4 = "        >> Résultat :";
    public const string R_N_LOGCOMHAN_5 = "        >> Enregistrement du serveur de Royaume(s)... ";
    public const string R_N_LOGCOMHAN_6 = "\n        >> Test ping: ";
    public const string R_N_LOGCOMHAN_7 = " >> La connexion du serveur de Royaume(s) avec l'id {0} a été abandonnée de façon inattendue. Reconnexion au prochain passage.";
    public const string R_N_LOGCOMHAN_8 = " >> Récupération des informations pour le compte : `{0}` (Requête {1}).\n";
    public const string R_D_LOGCOMHAN_REQUEST_ADDITION = "Demande d'ajout : envoi de l'inscription pour {0} royaumes";
    public const string R_D_LOGCOMHAN_CHARGEMENT_CONF = "Chargement de la configuration depuis : {0}";
    public const string R_D_LOGCOMHAN_ADRESSE_BRUTE = "Adresse logon brute : {0}";
    public const string R_D_LOGCOMHAN_ADRESSE_NORMALISEE = "Adresse logon normalisée : {0}";
    public const string R_N_LOGCOMHAN_OK = "Ok !\n";
    public const string R_N_LOGCOMHAN_PROMPT = "        >> ";
    public const string R_N_LOGCOMHAN_NEWLINE = "\n";
    public const string R_N_LOGCOMHAN_LATENCE = "{0} ms";
    public const string R_Y_LOGCOMHAN = " Connexion au serveur de Logon : Délais dépassé.\n";
    public const string R_Y_LOGCOMHAN_1 = " Connexion au serveur de Royaume(s) : Délais dépassé.\n";
    public const string R_E_LOGCOMHAN = " Échec de la connexion au serveur {0} - Port : {1}. Une nouvelle tentative sera faite ultérieurement.\n";
    public const string R_E_LOGCOMHAN_1 = " Échec.\n";
    public const string R_E_LOGCOMHAN_CONFIG_NOT_FOUND = "Fichier de configuration introuvable : {0}";
    public const string R_E_LOGCOMHAN_2 = "Le serveur de Royaume(s) avec l'id {0} a perdu la connexion.";
    public const string R_E_LOGCOMHAN_3 = "La connexion au serveur de Royaume(s) avec l'id {0} a été supprimée en raison du dépassement du délais du pong.";
    public const string R_E_LOGCOMHAN_4 = "\n   >> Aucun serveur de Royaume(s) trouvé. Ce serveur ne sera en ligne nulle part !\n";
    public const string R_E_CONLIS_CONFIG_NOT_FOUND = "Fichier de configuration non trouvé : {0}";
    public const string R_N_CONLIS_REMOTE_ENABLED = "La console distante est activée sur {0}:{1}";
    public const string R_D_STORAGE_CONNSTRING = "Chaîne de connexion : NULL";
    public const string R_E_STORAGE_TABLE_LOAD = "Erreur lors du chargement de la table {0} : {1}";
    public const string R_D_STORAGE_CONNSTRING_LOADED = "Chaîne de connexion chargée";
    public const string R_D_LOGCOMHAN_WAITING_FOR_CONNECTION = "Waiting for connection to {0} ({1}:{2}), {3:F1}s remaining";
}

public static class ClientManager
{
    public const string R_S_CLTMGR = "Interface créée";
    public const string R_D_CLTMGR = "Nouvel id de session max: {0}";
    public const string R_D_CLTMGR_1 = "Allocation de la session {0} pour l'id du compte {1}";
}

public static class ClusterManager
{
    public const string R_S_CLUSMGR = "Allocation du serveur de 'Monde' {0} à l'adresse:port {1}:{2}";
    public const string R_S_CLUSMGR_1 = "Allocation de l'instance {0} sur la map {1} pour le serveur {2}";
    public const string R_W_CLUSMGR = "Suppression de l'instance {0} sur la Map {1} suite à la déconnexion du serveur de 'Monde'";
    public const string R_W_CLUSMGR_1 = "Suppression de l'instance {0} suite à la déconnexion du serveur de 'Monde'";
    public const string R_W_CLUSMGR_2 = "Suppression de la Map {0} suite à la déconnexion du serveur de 'Monde'";
    public const string R_W_CLUSMGR_3 = "Suppression du serveur de 'Monde' {0} suite à la fermeture du socket";
}

public static class WorkerServer
{
    public const string R_D_WORKMGR = "Attribution du prototype d'instance sur la Map {0} pour le Worker {1}";
    public const string R_D_WORKMGR_1 = "Ne trouve pas d'instance. Le prototype sera utilisé...";
    public const string R_D_WORKMGR_1_1 = "Ne trouve pas d'instance. Le transfert est annulé...";
    public const string R_D_WORKMGR_2 = "HandleChannelAction opcode, action {0} non traitée";
    public const string R_D_WORKMGR_3 = "Réception de l'opcode ICMSG_CHANNEL_UPDATE ; type {0} mis à jour";
    public const string R_D_WORKMGR_4 = "Réception de l'opcode ICMSG_CHANNEL_UPDATE depuis le guid {0} du joueur";
    public const string R_D_WORKMGR_5 = "HandleChannelUpdate opcode, type {0} mise à jour non traitée";
    public const string R_D_WORKMGR_6 = "Quitte le canal de communication {0} for {1}";
    public const string R_D_WORKMGR_7 = "Rejoint le canal de communication {0} for {1}";
    public const string R_D_WORKMGR_8 = "HandleChannelUpdate opcode, UPDATE_CHANNELS_ON_ZONE_CHANGE";
    public const string R_S_WORKMGR = "Connexion sur le serveur de 'Monde' {0} avec succès pour le joueur {1}";
    public const string R_W_WORKMGR = "Session ID : {0} non trouvée pour la connexion du joueur";
    public const string R_W_WORKMGR_1 = "Joueur non trouvé dans la session (GUID: {0}) pour la connexion au serveur de 'Monde' {1}";
    public const string R_W_WORKMGR_2 = "La connexion du personnage pour le joueur (GUID: {0}) a été bloquée";
    public const string R_W_WORKMGR_3 = "Joueur non trouvé (GUID: {0})";
    public const string R_W_WORKMGR_DISCONNECTED_TIMEOUT = "Serveur Worker {0} déconnecté en raison d'un dépassement de délai";
    public const string R_W_WORKMGR_CHANNEL_JOIN = "CHANNEL_JOIN : impossible de trouver le joueur {0}";
    public const string R_W_WORKMGR_CHANNEL_PART = "CHANNEL_PART : impossible de trouver le joueur {0}";
    public const string R_W_WORKMGR_CHANNEL_SAY = "CHANNEL_SAY : impossible de trouver le joueur {0}";
    public const string R_E_WORKMGR = "Échec de la connexion sur le serveur de 'Monde' {0} pour le joueur {1}";   
    public const string R_E_WORKMGR_1 = "La session n'existe pas. Reporter aux développeurs";
    public const string R_E_WORKMGR_2 = "Paquet {0} non traité.\n";
    public const string R_E_WORKMGR_3 = "Ne peut pas créer le canal de communication {0} !";
    public const string R_E_WORKMGR_4 = "Pas de serveur valide pour le joueur : GUID '{0}'";
    public const string R_E_WORKMGR_5 = "Pas d'instance' valide pour le joueur : GUID '{0}'";
    public const string R_E_WORKMGR_6 = "Le résultat de la connexion {0} du personnage est non géré pour le joueur : GUID '{1}'";
    public const string R_N_WORKMGR = "Téléportation intra-server";
    public const string R_N_WORKMGR_1 = "Téléportation inter-server";
    public const string R_E_WORKMGR_ERROR_CLEARING_RECV_QUEUE = "Erreur lors du nettoyage de la file d'attente de réception : {0}";
    public const string R_E_WORKMGR_ERROR_DETACHING_INSTANCES = "Erreur lors du détachement des instances : {0}";
    public const string R_E_WORKMGR_DISPOSE_FAILED = "Échec de la suppression : {0}";
    public const string R_D_WORKMGR_TELEPORT_REQUEST = "session {0}, mapid {1}, instanceid {2}";
    public const string R_D_WORKMGR_CREATE_PLAYER_RESULT = "Réception de ICMSG_CREATE_PLAYER, résultat : {0}";
    public const string R_D_WORKMGR_CHANNEL_UPDATE_TYPE = "ChannelUpdate type: {0}";
    public const string R_D_WORKMGR_LFG_CHANNEL_JOIN = "{0}, unk {1}";
    public const string R_D_WORKMGR_DISPOSING = "Suppression du WorkerServer {0}";
}

public static class WorkerServerSocket
{
    public const string R_N_WORKSRVSOC = "Réponse à l'authentification. Le serveur est {0} ; build {1}";
    public const string R_E_WORKSRVSOC_BUILD_MISMATCH = "Supression du serveur pour cause de révision incorrecte (worker r{0} / realm r{1})";
    public const string R_E_WORKSRVSOC_INVALID_PACKET_SIZE = "Taille de paquet invalide: {0}.";
    public const string R_E_WORKSRVSOC_INVALID_OPCODE = "Opcode nul détecté ! Buffer size: {0}.";
    public const string R_E_WORKSRVSOC_INVALID_REGISTER_WORKER_PACKET = "Format de paquet ICMSG_REGISTER_WORKER invalide !";
}

public static class Master
{
    public const string R_E_MASTER = "Fatal: Le nom du répertoire des DBCs est trop long ! ({0} caractères max)";
    public const string R_E_MASTER_1 = "       Retour au nom par défaut 'dbc'";
    public const string R_E_MASTER_2 = "Un ou plusieurs fichiers'DBC' sont manquants";
    public const string R_E_MASTER_3 = "Ils sont absolument nécessaires pour le bon fonctionnement du serveur";
    public const string R_E_MASTER_4 = "Le serveur ne démarrera pas sans eux.";
    public const string R_E_MASTER_5 = "Ne peux pas ouvrir un des socket.";
    public const string R_E_MASTER_6 = "Un ou plusieurs paramètres sont manquants pour la directive Database.Realm";
    public const string R_E_MASTER_7 = "Échec de l'initialisation de la base de données principale. Fermeture du Core";
    public const string R_E_MASTER_8 = "Un ou plusieurs paramètres sont manquants pour la directive Database.Character";
    public const string R_E_MASTER_9 = "Echec du chargement du fichier de configuration. Veuillez vérifier votre fichier.";
    public const string R_E_MASTER_10 = "Impossible de réinitialiser l'instance de ClientMgr : backing field introuvable.";
    public const string R_N_MASTER = "Vérification du fichier de configuration : {0}";
    public const string R_N_MASTER_1 = "Appuyer sur les touches <Ctrl + C> pour permettre l'arrêt du serveur en toute sécurité.";
    public const string R_N_MASTER_2 = "Chargement des fichiers de configuration...";
    public const string R_N_MASTER_3 = "Chargement des fichiers DBC...";
    public const string R_N_MASTER_4 = "Ouverture du port pour le client...";
    public const string R_N_MASTER_5 = "Ouverture du port pour le serveur...";
    public const string R_N_MASTER_6 = "Début de la séquence d'arrêt du serveur à {0}.";
    public const string R_N_MASTER_7 = "Fermeture du LogonCommHandler";
    public const string R_N_MASTER_8 = "Fermeture de l'écouteur du serveur de monde (world listener)...";
    public const string R_N_MASTER_8_1 = "Ecouteur du serveur de monde (world listener) fermé...";
    public const string R_N_MASTER_9 = "Fermeture de l'écouteur serveur de travail (worker server listener)...";
    public const string R_N_MASTER_9_1 = "Ecouteur serveur de travail (worker server listener) fermé...";
    public const string R_N_MASTER_10 = "LogonCommHandler libéré et instance réinitialisée.";
    public const string R_N_MASTER_11 = "Fermeture de tous les sockets via SocketMgr...";
    public const string R_N_MASTER_11_1 = "Tous les sockets sont fermés...";
    public const string R_N_MASTER_12 = "Fichiers DBC déchargés...";
    public const string R_N_MASTER_13 = "Suppression des connexions à la base de données...";
    public const string R_N_MASTER_14 = "Connexions à la base de données supprimées.";
    public const string R_N_MASTER_15 = "Arrêt du NetworkThreadPool...";
    public const string R_N_MASTER_15_1 = "NetworkThreadPool arrêté avec succès.";
    public const string R_N_MASTER_16 = "Destruction du BufferPool...";
    public const string R_N_MASTER_16_1 = "BufferPool détruit avec succès.";
    public const string R_N_MASTER_17 = "Nettoyage des DBC/Storage...";
    public const string R_N_MASTER_17_1 = "DBC/Storage nettoyé avec succès.";
    public const string R_N_MASTER_18 = "Libération des ressources....";
    public const string R_N_MASTER_18_1 = "Ressources libérées avec succès.";
    public const string R_N_MASTER_19 = "Nettoyage des instances singleton (ClusterMgr, ClientMgr, ChannelMgr)...";
    public const string R_N_MASTER_20 = "Nettoyage des instances singleton terminé.";
    public const string R_N_MASTER_21 = "Séquence d'arrêt du serveur terminée avec succès.";
    public const string R_S_MASTER = "Chargement de la configuration avec succès.";
    public const string R_S_MASTER_1 = "Générateurs de nombres aléatoires initialisés.";
    public const string R_S_MASTER_2 = "Connexions établies...";
    public const string R_S_MASTER_3 = "Fichiers DBC chargés...";
    public const string R_S_MASTER_3_1 = "Chargement des données avec {0} threads (CPU).";
    public const string R_S_MASTER_3_2 = "Toutes les tâches de chargement sont terminées.";
    public const string R_S_MASTER_4 = "Sous-système réseau démarré.";
    public const string R_S_MASTER_5 = "Prêt à recevoir les connexions. Temps de démarrage: {0}ms\n";
    public const string R_S_MASTER_6 = "Fermeture terminée.";
    public const string R_W_MASTER = "Le chargement de la configuration a rencontré une ou plusieurs erreurs.";
    public const string R_W_MASTER_1 = "Directive die interceptée. Vous devez effacer ou commenter les directives die et die2 de votre fichier de configuration avant de continuer.";
    public const string R_W_MASTER_2 = "Waad est exécuté avec des privilèges de super-utilisateur (root)";
    public const string R_W_MASTER_3 = "Ce n'est pas nécessaire, et peut-être un possible risque de sécurité.";
    public const string R_W_MASTER_4 = "Appuyer sur les touches <Ctrl + C> et relancez le core WAAD avec un compte utilisateur sans privilèges.";
    public const string R_W_MASTER_5 = "Directive die interceptée: {0}";
    public const string R_N_MASTER_CH = "En attente de fermeture de toutes les requêtes de la base de données";
    public const string R_N_MASTER_CH_1 = "Toutes les opérations de base de données en attente ont été effacées.";
    public const string R_N_MASTER_CH_2 = "Données sauvegardées.";
    public const string R_N_MASTER_CH_3 = "Une exception a été provoquée pendant l'enregistrement des données.";
    public const string R_N_MASTER_CH_4 = "Fermeture.";
}

public static class ThreadingLogs
{
    public const string R_D_THREAD_START = "Démarrage du thread périodique pour {0} (intervalle: {1} ms).";
    public const string R_D_THREAD_STOP = "Arrêt du thread périodique pour {0}.";
    public const string R_E_THREAD_EXCEPTION = "Exception dans le thread périodique pour {0}: {1}";
    public const string R_W_THREAD_TIMEOUT = "Timeout lors de l'arrêt du thread pour {0}."; 
}

public static class ClusterInterface
{
    // Success
    public const string R_S_CLUSTER_CONNECTED = "Connecté au serveur de Royaume(s) ({0}).";
    public const string R_S_CLUSTER_WORKER_REGISTERED = "Worker enregistré auprès du serveur de Royaume(s).";
    public const string R_S_CLUSTER_SESSION_PLAYER_CONNECTED = "Session {0}: joueur {1} ({2}) connecté (carte {3}, instance {4}).";

    // Notice
    public const string R_N_CLUSTER_LATENCY = "Latence entre les serveurs de royaume(s) : {0} ms.";

    // Debug
    public const string R_D_CLUSTER_AUTH_REQUEST_RECEIVED = "Demande d'authentification reçue de {0} (build {1}).";
    public const string R_D_CLUSTER_INSTANCE_CREATED = "Instance {0} créée sur la carte {1}.";
    public const string R_D_CLUSTER_SESSION_REGISTERED = "Session {0} enregistrée pour le joueur {1} (carte {2}, instance {3}), chargement en cours.";
    public const string R_D_CLUSTER_PACKET_FORWARDED = "Transfert {0} vers le client (session {1}).";
    public const string R_D_CLUSTER_PACKET_RECEIVED = "Paquet reçu: opcode={0} (0x{1:X4}), size={2}";
    public const string R_D_CLUSTER_TELEPORT_RESULT = "Résultat téléport session {0}: mapid={1}, instanceid={2}, pos=({3},{4},{5},{6}), mêmeServeur={7}.";
    public const string R_D_CLUSTER_SESSION_DESTROYED = "Session {0} (joueur {1}) détruite.";
    public const string R_D_CLUSTER_TRANSPORTER_MAP_CHANGE = "Changement de carte du transporteur {0} vers {1} ({2},{3},{4}).";
    public const string R_D_CLUSTER_PLAYER_TELEPORT = "Téléportation session {0} (méthode {1}) vers carte {2}/instance {3} ({4},{5},{6}) pour session {7}.";
    public const string R_D_CLUSTER_PLAYER_DELETE_REQUESTED = "Suppression du personnage {0} demandée.";
    public const string R_D_CLUSTER_PACKED_PLAYER_INFO_RECEIVED = "Informations joueurs compressées reçues ({0} octets décompressés attendus).";
    public const string R_D_CLUSTER_PLAYER_INFO_REMOVED = "Informations du joueur {0} (session {1}) supprimées.";
    public const string R_D_CLUSTER_PLAYER_INFO_RECEIVED = "Informations du joueur {0} reçues.";
    public const string R_D_CLUSTER_CHANNEL_ACTION = "Action de canal {0} pour le joueur {1} (canal {2}).";
    public const string R_D_CLUSTER_CHANNEL_MESSAGE = "Message de canal '{0}' de {1}: {2} (forGm={3}, forced={4}).";

    // Error
    public const string R_E_CLUSTER_INVALID_PACKET_SIZE = "Taille de paquet invalide: {0}.";
    public const string R_E_CLUSTER_INVALID_OPCODE_BUFFER_SIZE = "Taille du buffer de l'opcode trop petite ! Elle doit être égale au moins à : {0}.";
    public const string R_E_CLUSTER_CONNECTION_FAILED = "Impossible de se connecter au serveur de Royaume(s) {0}:{1}.";
    public const string R_E_CLUSTER_AUTH_FAILED = "Authentification refusée par le serveur de Royaume(s).";
    public const string R_E_CLUSTER_REGISTRATION_FAILED = "Enregistrement du worker refusé (build incorrecte). Déconnexion.";
    public const string R_E_CLUSTER_INSTANCE_CREATION_FAILED = "Échec de création de l'instance {0} sur la carte {1}.";
    public const string R_E_CLUSTER_WOW_PACKET_INVALID_SIZE = "HandleWoWPacket: taille invalide {0}, session {1}.";
    public const string R_E_CLUSTER_WOW_PACKET_INVALID_SESSION = "HandleWoWPacket: session invalide {0}.";
    public const string R_E_CLUSTER_SESSION_SAVE_FAILED = "Echec de sauvegarde de la session {0}.";
    public const string R_E_CLUSTER_TELEPORT_INVALID_TARGET = "HandlePlayerTeleport: session cible invalide {0}.";

    // Warning
    public const string R_W_CLUSTER_CONNECTION_LOST = "Connexion au serveur de Royaume(s) perdue.";
    public const string R_W_CLUSTER_UNHANDLED_OPCODE = "Opcode de cluster non géré: {0}.";
    public const string R_W_CLUSTER_DUPLICATE_PLAYER = "Le joueur {0} est déjà connecté, connexion refusée (session {1}).";
    public const string R_W_CLUSTER_TELEPORT_UNEXPECTED_RESULT = "HandlePlayerTeleport: résultat inattendu {0}.";
    public const string R_W_CLUSTER_PLAYER_CREATION_NOT_IMPLEMENTED = "Création de personnage demandée pour le compte {0} (opcode {1}), système Player non porté.";
    public const string R_W_CLUSTER_CHANNEL_ACTION_UNHANDLED = "HandleChannelAction: action non gérée {0}.";
    public const string R_E_CLUSTER_CHAR_CREATE_INVALID_SIZE = "Taille CMSG_CHAR_CREATE invalide pour le compte {0}.";
    public const string R_S_CLUSTER_CHAR_CREATED = "Personnage {0} créé pour le compte {1}.";
}

public static class ObjectMgrMessages
{
            public const string W_E_OBJMGR_PLAYERCREATEINFO_LOAD_FAILED = "Impossible de charger playercreateinfo.";
    public const string W_E_OBJMGR_PLAYERCREATEINFO_TOO_FEW_COLUMNS = "La table playercreateinfo contient moins de 24 colonnes.";
    public const string W_E_OBJMGR_PLAYERCREATEINFO_INVALID_OR_DUPLICATE = "Entrée dans la table playercreateinfo invalide ou dupliquée pour race {0}, classe {1}.";
    public const string W_E_OBJMGR_PLAYERCREATEINFO_LOAD_ERROR = "Erreur de chargement de la table playercreateinfo: {0}";
    public const string W_E_OBJMGR_PLAYERCREATEINFO_NONE_LOADED = "Aucune entrée dans la table playercreateinfo n'a été chargée.";
    public const string W_N_OBJMGR_PLAYERCREATEINFO_LOADED = "{0} entrées dans la table playercreateinfo chargées.";
    public const string W_E_OBJMGR_CHARACTER_CREATE_FAILED = "Echec de création de personnage pour le compte {0}: {1}";
    public const string W_D_OBJMGR_CLEANUP = "Nettoyage des objets...";
    public const string W_E_OBJMGR_DBC_LOAD_SKILL_FACTION_FAILED = "Impossible de charger les DBC de compétences et de factions.";
    public const string W_E_OBJMGR_DBC_NOT_LOADED_VALIDATE_RACE = "Les DBCs ne sont pas chargés, impossibilité de valider la race.";
    public const string W_E_OBJMGR_DBC_NOT_LOADED_VALIDATE_CLASS = "Les DBCs ne sont pas chargés, impossibilité de valider la classe.";
}

public static class ItemPrototype
{
    public const string R_E_ITMPROTO_STATS_DATA_NULL = "StatsData est null.";
    public const string R_E_ITMPROTO_STATS_NOT_INITIALIZED = "Stats n'est pas correctement initialisé.";
    public const string R_E_ITMPROTO_STATS_DATA_NOT_ENOUGH = "StatsData n'a pas assez d'éléments.";
    public const string R_E_ITMPROTO_DAMAGE_DATA_NULL = "DamageData est null.";
    public const string R_E_ITMPROTO_DAMAGE_NOT_INITIALIZED = "Damage n'est pas correctement initialisé.";
    public const string R_E_ITMPROTO_DAMAGE_DATA_NOT_ENOUGH = "DamageData n'a pas assez d'éléments.";
    public const string R_E_ITMPROTO_SPELLS_DATA_NULL = "SpellsData est null.";
    public const string R_E_ITMPROTO_SPELLS_NOT_INITIALIZED = "Spells n'est pas correctement initialisé.";
    public const string R_E_ITMPROTO_SPELLS_DATA_NOT_ENOUGH = "SpellsData n'a pas assez d'éléments.";
    public const string R_E_ITMPROTO_SOCKETS_DATA_NULL = "SocketsData est null.";
    public const string R_E_ITMPROTO_SOCKETS_NOT_INITIALIZED = "Sockets n'est pas correctement initialisé.";
    public const string R_E_ITMPROTO_SOCKETS_DATA_NOT_ENOUGH = "SocketsData n'a pas assez d'éléments.";
}

public static class StorageMessages
{
    // Error messages
    public const string L_E_STORAGE_POOL_INIT = "Erreur lors de l'initialisation du pool à l'index {0} : {1}";
    public const string L_E_STORAGE_POOL_GET_FAILED = "Échec de l'allocation du pool de stockage !";
    public const string L_E_STORAGE_INDEX_OUT_OF_BOUNDS = "Index hors limites : {0}";
    public const string L_E_STORAGE_ENTRY_INSTANTIATION = "Erreur lors de l'instanciation de l'entrée {0} : {1}";
    public const string L_E_STORAGE_PROPERTY_FREE = "Erreur lors de la libération de la propriété {0} : {1}";
    public const string L_E_STORAGE_FIELDS_NULL = "Fields est null.";
    public const string L_E_STORAGE_ALLOCATED_NULL = "Allocated est null.";
    public const string L_E_STORAGE_FIELD_INDEX_OUT_OF_BOUNDS = "Index de champ hors limites : {0}";
    public const string L_E_STORAGE_ARRAY_INDEX_OUT_OF_BOUNDS = "Index de tableau hors limites : {0}";
    public const string L_E_STORAGE_UINT_CONVERSION = "Erreur lors de la conversion en uint pour {0} : {1}";
    public const string L_E_STORAGE_UINT_ARRAY_CONVERSION = "Erreur lors de la conversion en uint pour {0}[{1}] : {2}";
    public const string L_E_STORAGE_INT_CONVERSION = "Erreur lors de la conversion en int pour {0} : {1}";
    public const string L_E_STORAGE_STRING_CONVERSION = "Erreur lors de la conversion en string pour {0} : {1}";
    public const string L_E_STORAGE_FLOAT_CONVERSION = "Erreur lors de la conversion en float pour {0} : {1}";
    public const string L_E_STORAGE_BYTE_CONVERSION = "Erreur lors de la conversion en byte pour {0} : {1}";
    public const string L_E_STORAGE_PROPERTY_ASSIGNMENT = "Erreur lors de l'affectation de la propriété {0} à l'index {1} : {2}";
    public const string L_E_STORAGE_DB_TYPE_NOT_SET = "Le type de base de données n'est pas défini. Impossible de charger les données.";
    public const string L_E_STORAGE_CONNECTION_OPEN = "Erreur lors de l'ouverture de la connexion pour {0}: {1}";
    public const string L_E_STORAGE_MAX_ENTRY_RETRIEVAL = "Erreur lors de la récupération du MAX(entry) pour {0}: {1}";
    public const string L_E_STORAGE_INVALID_FORMAT = "Format invalide dans {0} ({1}/{2}), pas assez de données pour continuer.";
    public const string L_E_STORAGE_INVALID_FORMAT_RELOAD = "Format invalide dans {0} ({1}/{2}).";
    public const string L_E_STORAGE_ENTRY_LOAD = "Erreur lors du chargement d'une entrée dans {0}: {1}";
    public const string L_E_STORAGE_PARSE_STATS = "Erreur lors de l'appel de ParseStats: {0}";
    public const string L_E_STORAGE_PARSE_DAMAGE = "Erreur lors de l'appel de ParseDamage: {0}";
    public const string L_E_STORAGE_PARSE_SPELLS = "Erreur lors de l'appel de ParseSpells: {0}";
    public const string L_E_STORAGE_PARSE_SOCKETS = "Erreur lors de l'appel de ParseSockets: {0}";

    // Warning messages
    public const string L_W_STORAGE_ENTRY_ALREADY_ALLOCATED = "L'entrée {0} est déjà allouée.";
    public const string L_W_STORAGE_UNKNOWN_FIELD_FORMAT = "Format de champ inconnu : {0}";
    public const string L_W_STORAGE_MAX_EXCEEDS_LIMIT = "La table '{0}' a un maximum d'entrée de {1}, qui dépasse {2}. Les entrées au-delà de {2} ne seront pas chargées.";
    public const string L_W_STORAGE_INVALID_FORMAT_CONTINUE = "Format invalide dans {0} ({1}/{2}), chargement quand même car nous avons assez de données.";
    public const string L_W_STORAGE_ENTRY_ALLOCATION_FAILED = "Échec de l'allocation de l'entrée {0} dans {1}.";

    // Debug messages
    public const string L_D_STORAGE_NULL_PROPERTY_VALUE = "Valeur null pour la propriété {0}";
    public const string L_D_STORAGE_SELECT_MAX = "SELECT MAX pour {0} : {1}ms";
    public const string L_D_STORAGE_LOAD_PROGRESS = "{0}: {1} entrées chargées ({2:F0} items/sec)";

    // Notice messages
    public const string L_N_STORAGE_CACHE_CLEANUP = "Suppression du cache de la table `{0}`...";
    public const string L_N_STORAGE_ENTRIES_LOADED = "{0} entrées chargées depuis {1} en {2}ms ({3:F0} items/sec).";
    public const string L_N_STORAGE_ADDITIONAL_ENTRIES_LOADED = "{0} entrées chargées depuis la table {1}.";
    public const string L_N_STORAGE_RELOADING_CACHE = "Rechargement du cache de la base de données depuis `{0}`...";
}

public static class StorageManager
{
    public const string R_E_STORAGE_DBC_NOT_FULLY_LOADED = "ERREUR: Les DBCs ne sont pas complètement chargés. Impossible de remplir les tâches de stockage.";
}