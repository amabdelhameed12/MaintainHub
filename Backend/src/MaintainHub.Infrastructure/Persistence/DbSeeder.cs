using MaintainHub.Application.Interfaces;
using MaintainHub.Domain.Entities;
using MaintainHub.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace MaintainHub.Infrastructure.Persistence;

// Fills an empty database with a realistic demo dataset: three facilities in
// Ha'il, their buildings and rooms, ~30 assets, a maintenance team and six
// months of work order history so the dashboard has something to show.
public static class DbSeeder
{
    private const string DemoPassword = "Passw0rd!";
    private const string DemoEmailDomain = "@maintainhub.demo";
    private const string DemoMarker = "DemoData";
    private const string DemoDataVersion = "2";
    private static readonly string[] RoleNames = { "Admin", "Supervisor", "Technician", "Requester" };

    public static async Task SeedAsync(AppDbContext context, IPasswordHasher passwordHasher)
    {
        await context.Database.MigrateAsync();

        if (!await context.Roles.AnyAsync())
        {
            context.Roles.AddRange(RoleNames.Select(name => new Role { Name = name }));
            await context.SaveChangesAsync();
        }

        await ResetOutdatedDemoDataAsync(context);

        if (await context.Sites.AnyAsync())
            return;

        var now = DateTime.UtcNow;
        var random = new Random(2026);

        // Facilities ----------------------------------------------------------
        var hq = new Site { Name = "المقر الرئيسي", Address = "حي النقرة، طريق الملك عبدالعزيز، حائل" };
        var dataCenter = new Site { Name = "مركز البيانات", Address = "حي المنتزه، حائل" };
        var warehouse = new Site { Name = "المستودعات المركزية", Address = "المنطقة الصناعية الثانية، حائل" };
        context.Sites.AddRange(hq, dataCenter, warehouse);
        await context.SaveChangesAsync();

        Location Loc(Site site, string name, string floor) => new() { Name = name, Floor = floor, SiteId = site.Id };

        var hqLobby = Loc(hq, "المبنى أ - الاستقبال", "الأرضي");
        var hqOffices = Loc(hq, "المبنى أ - المكاتب الإدارية", "الأول");
        var hqMeeting = Loc(hq, "المبنى أ - قاعة الاجتماعات الكبرى", "الثاني");
        var hqRoof = Loc(hq, "المبنى أ - السطح", "السطح");
        var hqBasement = Loc(hq, "المبنى ب - غرفة الكهرباء", "القبو");
        var dcServer = Loc(dataCenter, "قاعة الخوادم الرئيسية", "الأرضي");
        var dcUps = Loc(dataCenter, "غرفة UPS والبطاريات", "الأرضي");
        var dcNoc = Loc(dataCenter, "مركز المراقبة NOC", "الأول");
        var whStore = Loc(warehouse, "مستودع 1 - التخزين الجاف", "الأرضي");
        var whCold = Loc(warehouse, "مستودع 2 - التخزين المبرد", "الأرضي");
        var whYard = Loc(warehouse, "الساحة الخارجية", "خارجي");
        context.Locations.AddRange(hqLobby, hqOffices, hqMeeting, hqRoof, hqBasement, dcServer, dcUps, dcNoc, whStore, whCold, whYard);
        await context.SaveChangesAsync();

        // Categories ----------------------------------------------------------
        var hvac = new AssetCategory { Name = "التكييف والتبريد" };
        var electrical = new AssetCategory { Name = "الكهرباء والطاقة" };
        var plumbing = new AssetCategory { Name = "السباكة والمياه" };
        var fire = new AssetCategory { Name = "السلامة ومكافحة الحريق" };
        var elevators = new AssetCategory { Name = "المصاعد" };
        var security = new AssetCategory { Name = "الأنظمة الأمنية" };
        var it = new AssetCategory { Name = "البنية التقنية" };
        context.AssetCategories.AddRange(hvac, electrical, plumbing, fire, elevators, security, it);
        await context.SaveChangesAsync();

        // Assets --------------------------------------------------------------
        Asset A(string code, string name, AssetCategory cat, Location loc, string maker, string model, int ageMonths,
            AssetStatus status = AssetStatus.Operational) => new()
        {
            Code = code,
            Name = name,
            AssetCategoryId = cat.Id,
            LocationId = loc.Id,
            Manufacturer = maker,
            ModelNumber = model,
            SerialNumber = $"SN-{code.Replace("-", "")}-{random.Next(10000, 99999)}",
            PurchaseDate = now.AddMonths(-ageMonths).Date,
            Status = status
        };

        var assets = new List<Asset>
        {
            A("HVAC-001", "وحدة تكييف مركزية - سطح المبنى أ", hvac, hqRoof, "Carrier", "50TC-D12", 40),
            A("HVAC-002", "وحدة تكييف مركزية 2 - سطح المبنى أ", hvac, hqRoof, "Carrier", "50TC-D12", 40, AssetStatus.UnderMaintenance),
            A("HVAC-003", "مكيف سبليت - قاعة الاجتماعات", hvac, hqMeeting, "Gree", "GWH24", 22),
            A("HVAC-004", "مكيف دقيق CRAC - قاعة الخوادم 1", hvac, dcServer, "Vertiv", "Liebert PDX", 30),
            A("HVAC-005", "مكيف دقيق CRAC - قاعة الخوادم 2", hvac, dcServer, "Vertiv", "Liebert PDX", 30),
            A("HVAC-006", "وحدة تبريد المستودع المبرد", hvac, whCold, "Daikin", "ZEAS-15", 55),
            A("ELEC-001", "لوحة التوزيع الرئيسية MDB", electrical, hqBasement, "Schneider Electric", "Prisma P", 60),
            A("ELEC-002", "مولد كهربائي احتياطي 500 KVA", electrical, whYard, "Caterpillar", "C15", 48),
            A("ELEC-003", "نظام UPS الرئيسي 200 KVA", electrical, dcUps, "APC", "Symmetra PX", 26),
            A("ELEC-004", "نظام UPS الاحتياطي 200 KVA", electrical, dcUps, "APC", "Symmetra PX", 26),
            A("ELEC-005", "لوحة إنارة المكاتب الإدارية", electrical, hqOffices, "ABB", "SMISSLINE", 60),
            A("PLMB-001", "مضخة المياه الرئيسية", plumbing, hqBasement, "Grundfos", "CR 15-4", 50),
            A("PLMB-002", "سخان مياه مركزي", plumbing, hqBasement, "Ariston", "NTS 300", 35, AssetStatus.OutOfService),
            A("PLMB-003", "خزان المياه العلوي", plumbing, hqRoof, "Hasan", "GRP-20", 70),
            A("FIRE-001", "لوحة إنذار الحريق المركزية", fire, hqLobby, "Honeywell", "Notifier NFS2", 45),
            A("FIRE-002", "نظام إطفاء FM-200 - قاعة الخوادم", fire, dcServer, "Kidde", "FM-200 ECS", 30),
            A("FIRE-003", "مضخة الحريق الرئيسية", fire, whYard, "Pentair", "Aurora 481", 52),
            A("FIRE-004", "طفايات حريق - المستودع 1", fire, whStore, "Saudi Safety", "CO2-6KG", 14),
            A("ELEV-001", "مصعد الركاب رقم 1", elevators, hqLobby, "Otis", "Gen2", 64),
            A("ELEV-002", "مصعد الركاب رقم 2", elevators, hqLobby, "Otis", "Gen2", 64),
            A("ELEV-003", "مصعد البضائع", elevators, whStore, "KONE", "TranSys", 38),
            A("SEC-001", "نظام كاميرات المراقبة - المقر", security, hqLobby, "Hikvision", "DS-9632NI", 24),
            A("SEC-002", "نظام التحكم بالدخول - مركز البيانات", security, dcNoc, "HID", "VertX V1000", 28),
            A("SEC-003", "بوابة المستودعات الآلية", security, whYard, "FAAC", "844ER", 41),
            A("IT-001", "راك الشبكة الرئيسي Core", it, dcServer, "Cisco", "Catalyst 9500", 20),
            A("IT-002", "شاشات مركز المراقبة NOC", it, dcNoc, "Samsung", "VM55B-U", 18),
            A("IT-003", "نقاط الوصول اللاسلكية - المكاتب", it, hqOffices, "Aruba", "AP-515", 16),
        };
        context.Assets.AddRange(assets);
        await context.SaveChangesAsync();

        Asset AssetByCode(string code) => assets.First(a => a.Code == code);

        // People --------------------------------------------------------------
        var roles = await context.Roles.ToDictionaryAsync(r => r.Name, r => r.Id);
        User U(string name, string email, string role, string phone, Site site, bool active = true) => new()
        {
            FullName = name,
            Email = email,
            PasswordHash = passwordHasher.Hash(DemoPassword),
            RoleId = roles[role],
            PhoneNumber = phone,
            DefaultSiteId = site.Id,
            IsActive = active
        };

        var admin = U("فهد الشمري", "admin@maintainhub.demo", "Admin", "0551234501", hq);
        var supervisor = U("سعد الرشيدي", "supervisor@maintainhub.demo", "Supervisor", "0551234502", hq);
        var tech1 = U("محمد القحطاني", "technician@maintainhub.demo", "Technician", "0551234503", hq);
        var tech2 = U("عمر الحربي", "omar.harbi@maintainhub.demo", "Technician", "0551234504", dataCenter);
        var tech3 = U("ياسر العنزي", "yasser.anazi@maintainhub.demo", "Technician", "0551234505", warehouse);
        var tech4 = U("ماجد السبيعي", "majed.subaie@maintainhub.demo", "Technician", "0551234506", hq);
        var requester = U("نورة المطيري", "noura.mutairi@maintainhub.demo", "Requester", "0551234507", hq);
        context.Users.AddRange(admin, supervisor, tech1, tech2, tech3, tech4, requester);
        await context.SaveChangesAsync();

        var technicians = new[] { tech1, tech2, tech3, tech4 };
        User TechFor(Asset asset)
        {
            var siteId = context.Locations.Local.First(l => l.Id == asset.LocationId).SiteId;
            var local = technicians.Where(t => t.DefaultSiteId == siteId).ToArray();
            return local.Length > 0 ? local[random.Next(local.Length)] : technicians[random.Next(technicians.Length)];
        }

        // Preventive maintenance schedules -----------------------------------
        PmSchedule Pm(string title, string instructions, string code, PmFrequency frequency,
            WorkOrderPriority priority, int nextInDays) => new()
        {
            Title = title,
            Instructions = instructions,
            AssetId = AssetByCode(code).Id,
            Frequency = frequency,
            Priority = priority,
            NextRunAtUtc = now.Date.AddDays(nextInDays).AddHours(5),
            LastRunAtUtc = now.Date.AddDays(nextInDays - FrequencyDays(frequency)).AddHours(5)
        };

        var schedules = new[]
        {
            Pm("تنظيف فلاتر وحدات التكييف المركزية", "تنظيف أو استبدال الفلاتر، فحص الأحزمة، قياس ضغط الفريون.", "HVAC-001", PmFrequency.Monthly, WorkOrderPriority.Medium, 6),
            Pm("فحص مكيفات قاعة الخوادم", "قياس درجة الحرارة والرطوبة، فحص تسريب المياه، مراجعة سجل الإنذارات.", "HVAC-004", PmFrequency.Weekly, WorkOrderPriority.High, 2),
            Pm("تشغيل تجريبي للمولد الاحتياطي", "تشغيل المولد 30 دقيقة تحت حمل، فحص الزيت والوقود والبطارية.", "ELEC-002", PmFrequency.Weekly, WorkOrderPriority.High, 3),
            Pm("فحص بطاريات UPS", "قياس جهد البطاريات وتسجيل القراءات، فحص الحرارة والوصلات.", "ELEC-003", PmFrequency.Monthly, WorkOrderPriority.High, 12),
            Pm("الصيانة الدورية للمصاعد", "فحص الكوابح والأبواب والكابلات حسب اشتراطات الشركة المصنعة.", "ELEV-001", PmFrequency.Monthly, WorkOrderPriority.Medium, 9),
            Pm("اختبار نظام إنذار الحريق", "اختبار كواشف الدخان وأجراس الإنذار في جميع الطوابق.", "FIRE-001", PmFrequency.Quarterly, WorkOrderPriority.High, 21),
            Pm("فحص طفايات الحريق", "التأكد من الضغط وتاريخ الصلاحية وسلامة الختم.", "FIRE-004", PmFrequency.Quarterly, WorkOrderPriority.Low, 35),
            Pm("تعقيم خزان المياه العلوي", "تفريغ الخزان وتنظيفه وتعقيمه وأخذ عينة للتحليل.", "PLMB-003", PmFrequency.Yearly, WorkOrderPriority.Medium, 60),
        };
        context.PmSchedules.AddRange(schedules);
        await context.SaveChangesAsync();

        // Work orders ---------------------------------------------------------
        var templates = new (string Code, string Title, string Description, WorkOrderPriority Priority)[]
        {
            ("HVAC-001", "ضعف التبريد في المكاتب الإدارية", "الموظفون في الطابق الأول يشتكون من ارتفاع الحرارة بعد الظهر.", WorkOrderPriority.High),
            ("HVAC-002", "صوت غير طبيعي في ضاغط الوحدة 2", "صوت طقطقة مستمر عند تشغيل الضاغط.", WorkOrderPriority.High),
            ("HVAC-003", "تسريب مياه من مكيف قاعة الاجتماعات", "نقاط مياه على السقف المستعار أسفل الوحدة الداخلية.", WorkOrderPriority.Medium),
            ("HVAC-004", "إنذار ارتفاع حرارة في قاعة الخوادم", "نظام المراقبة سجّل 27 درجة في الممر البارد.", WorkOrderPriority.Critical),
            ("HVAC-006", "عدم ثبات حرارة المستودع المبرد", "الحرارة تتذبذب بين 4 و 9 درجات.", WorkOrderPriority.High),
            ("ELEC-001", "فصل متكرر لقاطع الدائرة رقم 12", "القاطع يفصل عدة مرات يومياً في الصباح.", WorkOrderPriority.High),
            ("ELEC-002", "المولد لم يعمل تلقائياً أثناء انقطاع التيار", "تأخر التشغيل الآلي أكثر من دقيقتين.", WorkOrderPriority.Critical),
            ("ELEC-003", "إنذار بطارية ضعيفة في UPS", "الشاشة تعرض تحذير Battery Replace.", WorkOrderPriority.High),
            ("ELEC-005", "إنارة معطلة في ممر المكاتب", "ست لمبات LED لا تعمل في الممر الشرقي.", WorkOrderPriority.Low),
            ("PLMB-001", "ضغط مياه منخفض في الطابق الثاني", "ضعف واضح في ضغط المياه بدورات المياه.", WorkOrderPriority.Medium),
            ("PLMB-002", "السخان المركزي لا يسخن", "المياه باردة في جميع المغاسل منذ الصباح.", WorkOrderPriority.Medium),
            ("PLMB-003", "تسريب من خط تغذية الخزان العلوي", "مياه متجمعة على السطح بجانب الخزان.", WorkOrderPriority.Medium),
            ("FIRE-001", "عطل في كاشف دخان بالطابق الثاني", "اللوحة تعرض Fault على المنطقة Z2-04.", WorkOrderPriority.High),
            ("FIRE-003", "تسريب بسيط في مضخة الحريق", "قطرات مستمرة من جلبة المضخة.", WorkOrderPriority.Medium),
            ("ELEV-001", "المصعد 1 يتوقف بين الطوابق", "توقف المصعد مرتين هذا الأسبوع بين الأول والثاني.", WorkOrderPriority.Critical),
            ("ELEV-002", "باب المصعد 2 لا يغلق بسلاسة", "الباب يرتد عند الإغلاق.", WorkOrderPriority.Medium),
            ("ELEV-003", "زر الطابق الأول في مصعد البضائع معطل", "الزر لا يستجيب.", WorkOrderPriority.Low),
            ("SEC-001", "كاميرتان لا تعرضان صورة", "الكاميرات 07 و 11 في الاستقبال بدون إشارة.", WorkOrderPriority.Medium),
            ("SEC-002", "قارئ البطاقات لا يقرأ عند باب قاعة الخوادم", "الموظفون يدخلون بالمفتاح اليدوي مؤقتاً.", WorkOrderPriority.High),
            ("SEC-003", "البوابة الآلية تفتح ببطء", "تأخر واضح في الفتح والإغلاق.", WorkOrderPriority.Low),
            ("IT-002", "إحدى شاشات NOC بها خطوط أفقية", "الشاشة الثالثة من اليسار.", WorkOrderPriority.Low),
            ("IT-003", "انقطاع الواي فاي في المكاتب الإدارية", "نقطة الوصول AP-03 تعيد التشغيل باستمرار.", WorkOrderPriority.Medium),
        };

        var reporters = new[]
        {
            ("نورة المطيري", "0561112233"), ("عبدالرحمن الفايز", "0549876543"), ("هيا السالم", "0533221100"),
            ("تركي البقمي", "0507654321"), ("موظف الاستقبال", null as string)
        };

        var resolutions = new[]
        {
            "تم استبدال القطعة التالفة واختبار التشغيل بنجاح.",
            "تم التنظيف والمعايرة وعاد النظام للعمل بشكل طبيعي.",
            "تم شد الوصلات واستبدال المصهر، القراءات طبيعية.",
            "تمت إعادة الضبط وتحديث الإعدادات، تمت المتابعة لمدة ساعة دون مشاكل.",
        };

        var workOrders = new List<WorkOrder>();
        var plan = new List<(int TemplateIndex, int DaysAgo, WorkOrderStatus Target, WorkOrderSource Source)>();

        // Historical, finished work spread over the last six months.
        for (var i = 0; i < 34; i++)
        {
            var daysAgo = random.Next(8, 175);
            var target = i % 6 == 0 && daysAgo < 20 ? WorkOrderStatus.Completed : WorkOrderStatus.Closed;
            plan.Add((random.Next(templates.Length), daysAgo, target,
                i % 3 == 0 ? WorkOrderSource.PublicQrReport : WorkOrderSource.InternalApp));
        }

        // A couple that were rejected or cancelled.
        plan.Add((8, 40, WorkOrderStatus.Rejected, WorkOrderSource.PublicQrReport));
        plan.Add((20, 25, WorkOrderStatus.Cancelled, WorkOrderSource.InternalApp));

        // The live backlog the team is working on right now.
        plan.AddRange(new[]
        {
            (3, 0, WorkOrderStatus.New, WorkOrderSource.InternalApp),
            (14, 0, WorkOrderStatus.Assigned, WorkOrderSource.PublicQrReport),
            (12, 1, WorkOrderStatus.InProgress, WorkOrderSource.InternalApp),
            (1, 2, WorkOrderStatus.InProgress, WorkOrderSource.InternalApp),
            (18, 1, WorkOrderStatus.Assigned, WorkOrderSource.PublicQrReport),
            (10, 4, WorkOrderStatus.OnHold, WorkOrderSource.InternalApp),
            (2, 3, WorkOrderStatus.InProgress, WorkOrderSource.PublicQrReport),
            (17, 0, WorkOrderStatus.New, WorkOrderSource.PublicQrReport),
            (21, 2, WorkOrderStatus.Assigned, WorkOrderSource.InternalApp),
            (9, 6, WorkOrderStatus.New, WorkOrderSource.PublicQrReport),
            (15, 1, WorkOrderStatus.New, WorkOrderSource.InternalApp),
            (5, 2, WorkOrderStatus.Completed, WorkOrderSource.InternalApp),
        });

        foreach (var (templateIndex, daysAgo, target, source) in plan)
        {
            var t = templates[templateIndex];
            var asset = AssetByCode(t.Code);
            var createdAt = now.AddDays(-daysAgo).AddHours(-random.Next(1, 9)).AddMinutes(-random.Next(0, 59));
            var reporter = source == WorkOrderSource.PublicQrReport ? reporters[random.Next(reporters.Length)] : (null, null);

            var wo = WorkOrder.Create(t.Title, t.Description, WorkOrderType.Corrective, t.Priority, source,
                asset.Id, reporter.Item1, reporter.Item2, createdAt);
            wo.CreatedAtUtc = createdAt;
            wo.CreatedBy = source == WorkOrderSource.PublicQrReport ? "qr-scan" : supervisor.Email;

            var tech = TechFor(asset);
            var clock = createdAt;
            DateTime Step(int minMinutes, int maxMinutes)
            {
                clock = clock.AddMinutes(random.Next(minMinutes, maxMinutes));
                if (clock > now) clock = now.AddMinutes(-random.Next(5, 60));
                return clock;
            }

            if (target == WorkOrderStatus.Rejected)
            {
                wo.Reject("البلاغ مكرر لبلاغ سابق تم حله.", supervisor.FullName);
                Stamp(wo, Step(30, 180));
            }
            else if (target == WorkOrderStatus.Cancelled)
            {
                wo.Assign(tech.Id, supervisor.FullName);
                Stamp(wo, Step(20, 120));
                wo.Cancel(supervisor.FullName);
                Stamp(wo, Step(60, 600));
            }
            else if (target != WorkOrderStatus.New)
            {
                wo.Assign(tech.Id, supervisor.FullName);
                Stamp(wo, Step(10, 90));

                if (target is not WorkOrderStatus.Assigned)
                {
                    wo.Start(tech.FullName);
                    wo.StartedAtUtc = Step(20, 240);
                    Stamp(wo, wo.StartedAtUtc.Value);

                    if (target == WorkOrderStatus.OnHold)
                    {
                        wo.Hold(tech.FullName);
                        Stamp(wo, Step(60, 240));
                    }
                    else if (target is WorkOrderStatus.Completed or WorkOrderStatus.Closed)
                    {
                        // Most jobs land inside their SLA; roughly one in five runs late.
                        var sla = (int)(wo.DueAtUtc - createdAt).TotalMinutes;
                        var late = random.Next(5) == 0;
                        var finishOffset = late ? sla + random.Next(60, 1440) : random.Next(sla / 4 + 30, Math.Max(sla / 4 + 31, sla - 30));
                        wo.Complete(resolutions[random.Next(resolutions.Length)], tech.FullName);
                        var done = createdAt.AddMinutes(finishOffset);
                        if (done > now) done = now.AddMinutes(-random.Next(10, 90));
                        wo.CompletedAtUtc = done;
                        clock = done;
                        Stamp(wo, done);

                        if (target == WorkOrderStatus.Closed)
                        {
                            wo.Close(supervisor.FullName);
                            wo.ClosedAtUtc = Step(60, 1440);
                            Stamp(wo, wo.ClosedAtUtc.Value);
                        }
                    }
                }
            }

            // Keep the live backlog believable: only jobs that have been open
            // for a few days are past their SLA, the rest are still on time.
            var isOpen = target is WorkOrderStatus.New or WorkOrderStatus.Assigned
                or WorkOrderStatus.InProgress or WorkOrderStatus.OnHold;
            if (isOpen && daysAgo < 3)
                wo.DueAtUtc = now.AddHours(random.Next(5, 60));

            workOrders.Add(wo);
        }

        // A few work orders generated by the PM schedules.
        foreach (var pm in schedules.Take(4))
        {
            var created = pm.LastRunAtUtc ?? now.AddDays(-7);
            var asset = assets.First(a => a.Id == pm.AssetId);
            var wo = WorkOrder.Create(pm.Title, pm.Instructions, WorkOrderType.Preventive, pm.Priority,
                WorkOrderSource.PreventiveSchedule, asset.Id, null, null, created);
            wo.CreatedAtUtc = created;
            wo.CreatedBy = "system";
            wo.PmScheduleId = pm.Id;
            var tech = TechFor(asset);
            wo.Assign(tech.Id, "system");
            Stamp(wo, created.AddMinutes(1));
            if (created >= now.AddDays(-2))
                wo.DueAtUtc = now.AddDays(1);
            else
            {
                wo.Start(tech.FullName);
                wo.StartedAtUtc = created.AddHours(3);
                Stamp(wo, wo.StartedAtUtc.Value);
                wo.Complete("تم تنفيذ بنود الصيانة الوقائية كاملة.", tech.FullName);
                wo.CompletedAtUtc = created.AddHours(5);
                Stamp(wo, wo.CompletedAtUtc.Value);
            }
            workOrders.Add(wo);
        }

        context.WorkOrders.AddRange(workOrders);
        await context.SaveChangesAsync();

        // Comments on the open, active jobs.
        var active = workOrders.Where(w => w.Status is WorkOrderStatus.InProgress or WorkOrderStatus.OnHold).ToList();
        foreach (var wo in active)
        {
            var tech = technicians.First(t => t.Id == wo.AssignedToUserId);
            context.Set<WorkOrderComment>().AddRange(
                new WorkOrderComment
                {
                    WorkOrderId = wo.Id, UserId = tech.Id, CreatedAtUtc = (wo.StartedAtUtc ?? now).AddMinutes(15),
                    Body = "تم الوصول للموقع وبدء الفحص المبدئي."
                },
                new WorkOrderComment
                {
                    WorkOrderId = wo.Id, UserId = wo.Status == WorkOrderStatus.OnHold ? tech.Id : supervisor.Id,
                    CreatedAtUtc = (wo.StartedAtUtc ?? now).AddMinutes(75),
                    Body = wo.Status == WorkOrderStatus.OnHold
                        ? "بانتظار وصول قطعة الغيار من المورد، المتوقع خلال يومين."
                        : "يرجى تحديث الحالة فور الانتهاء وإرفاق صورة بعد الإصلاح."
                });
        }

        // Notifications for the people who will log in to the demo.
        Notification N(User user, NotificationType type, string title, string body, WorkOrder? wo, int minutesAgo, bool read = false) => new()
        {
            UserId = user.Id,
            Type = type,
            Title = title,
            Body = body,
            WorkOrderId = wo?.Id,
            IsRead = read,
            ReadAtUtc = read ? now.AddMinutes(-minutesAgo + 5) : null,
            CreatedAtUtc = now.AddMinutes(-minutesAgo)
        };

        var overdue = workOrders.Where(w => w.IsOverdue(now)).Take(2).ToList();
        var newest = workOrders.Where(w => w.Status == WorkOrderStatus.New).OrderByDescending(w => w.CreatedAtUtc).First();
        var assignedToTech1 = workOrders.Where(w => w.AssignedToUserId == tech1.Id && w.Status == WorkOrderStatus.Assigned)
            .Concat(workOrders.Where(w => w.AssignedToUserId == tech1.Id))
            .Concat(workOrders.Where(w => w.AssignedToUserId != null))
            .First();

        var notifications = new List<Notification>
        {
            N(supervisor, NotificationType.WorkOrderStatusChanged, "بلاغ جديد عبر رمز QR", $"تم استلام بلاغ: {newest.Title}", newest, 25),
            N(tech1, NotificationType.WorkOrderAssigned, "تم إسناد أمر صيانة إليك", assignedToTech1.Title, assignedToTech1, 90),
            N(tech1, NotificationType.PmDue, "صيانة وقائية مستحقة", schedules[0].Title, null, 600, read: true),
            N(admin, NotificationType.WorkOrderStatusChanged, "اكتمل أمر صيانة", "تم إكمال أمر صيانة وبانتظار الإغلاق.",
                workOrders.First(w => w.Status == WorkOrderStatus.Completed), 180),
        };
        foreach (var wo in overdue)
        {
            notifications.Add(N(supervisor, NotificationType.WorkOrderOverdue, "أمر صيانة متأخر", wo.Title, wo, 45));
            notifications.Add(N(admin, NotificationType.WorkOrderOverdue, "أمر صيانة متأخر", wo.Title, wo, 45));
        }
        context.Notifications.AddRange(notifications);

        // Assets with an open job are shown as under maintenance.
        foreach (var wo in workOrders.Where(w => w.Status is WorkOrderStatus.InProgress or WorkOrderStatus.OnHold))
        {
            var asset = assets.First(a => a.Id == wo.AssetId);
            if (asset.Status == AssetStatus.Operational) asset.MarkUnderMaintenance();
        }

        context.AuditLogs.Add(new AuditLog
        {
            EntityName = DemoMarker,
            EntityId = DemoDataVersion,
            Action = "Seeded",
            Details = "Demo dataset",
            OccurredAtUtc = now
        });

        await context.SaveChangesAsync();
    }

    // Demo databases are rebuilt when the demo dataset changes. A database is
    // only treated as demo data when every account in it is a demo account,
    // so a database holding real users is never cleared.
    private static async Task ResetOutdatedDemoDataAsync(AppDbContext context)
    {
        if (!await context.Sites.IgnoreQueryFilters().AnyAsync()) return;

        var demoOnly = await context.Users.IgnoreQueryFilters().AllAsync(u => u.Email.EndsWith(DemoEmailDomain));
        var upToDate = await context.AuditLogs.IgnoreQueryFilters()
            .AnyAsync(a => a.EntityName == DemoMarker && a.EntityId == DemoDataVersion);
        if (!demoOnly || upToDate) return;

        await context.Notifications.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.WorkOrderComments.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.WorkOrderAttachments.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.WorkOrderStatusHistories.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.WorkOrders.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.PmSchedules.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.Assets.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.AssetCategories.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.RefreshTokens.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.AuditLogs.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.Users.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.Locations.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.Sites.IgnoreQueryFilters().ExecuteDeleteAsync();
    }

    // The domain methods stamp transitions with "now"; for seeded history we
    // move the latest transition back to when it would really have happened.
    private static void Stamp(WorkOrder workOrder, DateTime atUtc)
    {
        var last = workOrder.StatusHistory.Last();
        last.ChangedAtUtc = atUtc;
        last.CreatedAtUtc = atUtc;
        foreach (var entry in workOrder.StatusHistory.Where(h => h.CreatedAtUtc == default))
            entry.CreatedAtUtc = entry.ChangedAtUtc;
    }

    private static int FrequencyDays(PmFrequency frequency) => frequency switch
    {
        PmFrequency.Daily => 1,
        PmFrequency.Weekly => 7,
        PmFrequency.Monthly => 30,
        PmFrequency.Quarterly => 91,
        PmFrequency.Yearly => 365,
        _ => 30
    };
}
