/* =====================================================================
   GestionCabinet - Données de test pour le Dashboard et le Calendrier
   Ajoute des rendez-vous autour de la date du jour, avec les patients
   et médecins existants. La structure des tables n'est pas modifiée.
   Statuts utilisés : Planifié, Confirmé, En attente, En consultation,
                      Terminé, Annulé
   Pour supprimer ces RDV : DELETE FROM RendezVous WHERE motif_rdv LIKE N'%\[test\]%' ESCAPE '\'
   ===================================================================== */
USE GestionCabinet;
GO
DECLARE @j DATE = CAST(GETDATE() AS DATE);
DECLARE @now TIME(0) = CAST(GETDATE() AS TIME(0));

INSERT INTO dbo.RendezVous (date_rdv, debut_rdv, duree_rdv, motif_rdv, statut_rdv, id_patient, id_medecin) VALUES
 -- aujourd'hui
 (@j, '09:00', 30, N'Contrôle tension [test]',   N'Terminé',          5, 3),
 (@j, '09:30', 30, N'Fièvre [test]',             N'Terminé',          2, 1),
 (@j, DATEADD(MINUTE, -25, @now), 30, N'Grippe [test]',      N'En consultation', 6, 1),
 (@j, DATEADD(MINUTE, -15, @now), 30, N'Suivi [test]',       N'En attente',      1, 5),
 (@j, DATEADD(MINUTE,  -8, @now), 20, N'Vaccination [test]', N'En attente',      9, 2),
 (@j, DATEADD(MINUTE,  -3, @now), 45, N'Bilan cardiaque [test]', N'En attente',  8, 3),
 (@j, '15:30', 30, N'Otite [test]',              N'Confirmé',         3, 2),
 (@j, '16:00', 30, N'Eczéma [test]',             N'Planifié',         7, 4),
 (@j, '17:00', 30, N'Consultation [test]',       N'Planifié',        10, 5),
 -- demain
 (DATEADD(DAY, 1, @j), '09:00', 30, N'Contrôle [test]',        N'Confirmé', 4, 1),
 (DATEADD(DAY, 1, @j), '10:30', 30, N'Certificat sport [test]', N'Planifié', 6, 5),
 (DATEADD(DAY, 1, @j), '14:00', 45, N'Bilan cardiaque [test]',  N'Planifié', 8, 3),
 -- jours suivants
 (DATEADD(DAY, 2, @j), '09:30', 30, N'Consultation [test]', N'Planifié', 15, 1),
 (DATEADD(DAY, 2, @j), '11:00', 30, N'Acné [test]',         N'Planifié', 7, 4),
 (DATEADD(DAY, 5, @j), '10:00', 20, N'Vaccination [test]',  N'Planifié', 3, 2),
 (DATEADD(DAY, 5, @j), '11:30', 30, N'Suivi [test]',        N'Planifié', 1, 5),
 (DATEADD(DAY, 5, @j), '15:00', 30, N'Contrôle [test]',     N'Planifié', 2, 1),
 (DATEADD(DAY, 5, @j), '16:30', 30, N'Consultation [test]', N'Planifié', 10, 1),
 (DATEADD(DAY, 6, @j), '09:00', 30, N'Contrôle [test]',     N'Planifié', 5, 3),
 (DATEADD(DAY, 8, @j), '10:00', 30, N'Consultation [test]', N'Planifié', 9, 2),
 (DATEADD(DAY, 8, @j), '14:30', 30, N'Suivi [test]',        N'Planifié', 4, 5),
 (DATEADD(DAY, 12, @j), '09:30', 30, N'Contrôle [test]',    N'Planifié', 6, 1),
 -- jours passés
 (DATEADD(DAY, -2, @j), '10:00', 30, N'Consultation [test]', N'Terminé', 10, 5),
 (DATEADD(DAY, -2, @j), '11:00', 30, N'Suivi [test]',        N'Terminé', 3, 2),
 (DATEADD(DAY, -9, @j), '09:00', 30, N'Contrôle [test]',     N'Terminé', 8, 3),
 (DATEADD(DAY, -14, @j), '15:00', 30, N'Consultation [test]', N'Terminé', 2, 1);
GO
SELECT statut_rdv, COUNT(*) AS nb FROM dbo.RendezVous GROUP BY statut_rdv;
