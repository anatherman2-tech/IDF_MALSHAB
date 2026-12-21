using IDF_MALSHAB;
using VIEW_MODEL_IDFF;

namespace Test
{
    public class Program
    {
        static void Main(string[] args)
        {
            // ========== Cities
            CitiesDB cdb = new();
            CitiesList cList = cdb.SelectAll();

            // UPDATE
            Cities cityToUpdate = cList.First();
            cityToUpdate.CityName += "אאא";

            cdb.Update(cityToUpdate);
            int x11 = cdb.SaveChanges();
            Console.WriteLine($"{x11} rows were updated");

            // INSERT
            Cities myCity = new Cities()
            {
                CityName = "ירושלים"
            };
            cdb.Insert(myCity);
            int x12 = cdb.SaveChanges();

            Console.WriteLine($"{x12} rows inserted");
            
            int count1 = 0;
            foreach (Cities c in cList)
            {
                Console.WriteLine(c.CityName);
                count1++;
            }
            cList = cdb.SelectAll();
            //delete
            Cities cit = cList[count1-1];
            cdb.Delete(cit);
            int y1 = cdb.SaveChanges();
            Console.WriteLine($"{y1} rows were deleted");


            //SubjectsType=========

            SubjectsTypeDB stdb = new();
            SubjectsTypeList stList = stdb.SelectAll();
            //update
            SubjectsType st = stList.First();
            st.SubjectName += "אאא";

            stdb.Update(st);
            int x1 = stdb.SaveChanges();
            Console.WriteLine($"{x1} rows were updated");
            //insert
            SubjectsType mySubjectType = new SubjectsType()
            {
                SubjectName = "2מתמטיקה"
            };
            stdb.Insert(mySubjectType);
            int x55 = stdb.SaveChanges();
            Console.WriteLine($"{x55} rows inserted");
            int count2 = 0;
            foreach (SubjectsType s in stList)
            {
                Console.WriteLine(s.SubjectName);
                count2++;
            }
            stList = stdb.SelectAll();
            //delete
            SubjectsType sub = stList[count2 - 1];
            stdb.Delete(sub);
            int y2 = stdb.SaveChanges();
            Console.WriteLine($"{y2} rows were deleted");


            // RecordsType===================
            RecordsTypeDB rtdb = new();
            RecordsTypeList rtList = rtdb.SelectAll();
            //update
            RecordsType rt = rtList.First();
            rt.Description += "אאא";

            rtdb.Update(rt);
            int x7 = rtdb.SaveChanges();
            Console.WriteLine($"{x7} rows were updated");
            //insert
            RecordsType myRecordsType = new RecordsType()
            {
                Description = "רשומה רפואית"
            };
            rtdb.Insert(myRecordsType);
            int x = rtdb.SaveChanges();

            Console.WriteLine($"{x} rows inserted");

            foreach (RecordsType record in rtList)
                Console.WriteLine(record.Description);
            rtList = rtdb.SelectAll();
            //delete
            RecordsType rec = rtList[rtList.Count() - 1];
            rtdb.Delete(rec);
            int y3 = rtdb.SaveChanges();
            Console.WriteLine($"{y3} rows were deleted");


            // StatusType=================
            StatusTypeDB sdb = new();
            StatusTypeList sList = sdb.SelectAll();
            //update
            StatusType status = sList.First();
            status.Status += "אאא";

            sdb.Update(status);
            int x8 = sdb.SaveChanges();
            Console.WriteLine($"{x8} rows were updated");
            //insert
            StatusType myStatusType = new StatusType()
            {
                Status = "פעיל"
            };
            sdb.Insert(myStatusType);
            int x32 = sdb.SaveChanges();

            Console.WriteLine($"{x32} rows inserted");
            sList = sdb.SelectAll();
            foreach (StatusType s in sList)
                Console.WriteLine(s.Status);
            sList = sdb.SelectAll();
            //delete
            StatusType sta = sList[sList.Count() - 1];
            sdb.Delete(sta);
            int y4 = sdb.SaveChanges();
            Console.WriteLine($"{y4} rows were deleted");
            // ArmyTasksType==============
            ArmyTasksTypeDB atdb = new();
            ArmyTasksTypeList atList = atdb.SelectAll();
            //update
            ArmyTasksType at = atList.First();
            at.TaskType += "אאא";

            atdb.Update(at);
            int x10 = atdb.SaveChanges();
            Console.WriteLine($"{x10} rows were updated");
            //insert
            ArmyTasksType myArmyTaskType = new ArmyTasksType()
            {
                TaskType = "תפקיד xxx"
            };
            atdb.Insert(myArmyTaskType);
            int x22 = atdb.SaveChanges();

            Console.WriteLine($"{x22} rows inserted");

            foreach (ArmyTasksType a in atList)
                Console.WriteLine(a.TaskType);
            atList = atdb.SelectAll();
            //delete
            ArmyTasksType att = atList[atList.Count() - 1];
            atdb.Delete(att);
            int y5 = atdb.SaveChanges();
            Console.WriteLine($"{y5} rows were deleted");

            // Person==========
            PersonDB pdb = new PersonDB();
            PersonList pList = pdb.SelectAll();
            //update
            Person person = pList.First();
            person.PrivateName += "אאא";

            pdb.Update(person);
            int x2 = pdb.SaveChanges();
            Console.WriteLine($"{x2} rows were updated");
            //insert
            Person myPerson = new Person()
            {
                PersonID = "123456789",
                PrivateName = "דני",
                FamilyName = "כהן",
                Email = "dani@gmail.com",
                PhoneNumber = "0501234567",
                BirthDate = new DateTime(2005, 5, 10),
                LivingCity = cList[6],
                StreetNumber = "הרצל 10",
                Pass = "1234"
            };
            pdb.Insert(myPerson);
            int x225 = pdb.SaveChanges();

            Console.WriteLine($"{x225} rows inserted");

            foreach (Person p in pList)
                Console.WriteLine(p.PrivateName);
            pList = pdb.SelectAll();
            //delete
            Person per = pList.Last();
            pdb.Delete(per);
            int y6 = pdb.SaveChanges();
            Console.WriteLine($"{y6} rows were deleted");

            // Malshab========
            MalshabDB mdb = new();
            MalshabList mList = mdb.SelectAll();
            foreach (Malshab maa in mList)
                Console.WriteLine(maa);
            //update
            Malshab m = mList.First();
            m.Status.Status += "אאא";

            mdb.Update(m);
            int x3 = mdb.SaveChanges();
            Console.WriteLine($"{x3} rows were updated");
            //insert
            Malshab myMalshab = new Malshab()
            {
                PersonID = "555555555",
                PrivateName = "דני",
                FamilyName = "כהן",
                Email = "dani@example.com",
                PhoneNumber = "0501234567",
                BirthDate = new DateTime(2005, 5, 10),
                LivingCity = myCity,
                StreetNumber = "הרצל 10",
                Pass = "1234",
                

                GiyusDate = new DateTime(2027, 3, 15),
                Status = sList.First(),
                Shibutz = "יחידת מודיעין"
            };
            mdb.Insert(myMalshab);
            int x2425 = mdb.SaveChanges();

            Console.WriteLine($"{x2425} rows inserted");
            foreach (Malshab mal in mList)
                Console.WriteLine(mal.Status);
            mList = mdb.SelectAll();
            //delete
            Malshab mals = mList[mList.Count()-1];
            mdb.Delete(mals);
            int y7 = mdb.SaveChanges();
            Console.WriteLine($"{y7} rows were deleted");

            //armyperson============
            ArmyPersonDB apdb = new();
            ArmyPersonList apList = apdb.SelectAll();
            //update
            ArmyPerson ap = apList.First();
            ap.Email += "aaa";
            apdb.Update(ap);
            int x44 = apdb.SaveChanges();
            Console.WriteLine($"{x44} rows were updated");
            //insert
            ArmyPerson myArmyPerson = new ArmyPerson()
            {
                PersonID = "44444444444444",
                PrivateName = "דני",
                FamilyName = "כהן",
                Email = "dani222222@gmail.com",
                PhoneNumber = "0507867667",
                BirthDate = new DateTime(2005, 5, 10),
                LivingCity = myCity,
                StreetNumber = "הרצל 10",
                Pass = "1234"
            };
            apdb.Insert(myArmyPerson);
            int x242 = apdb.SaveChanges();

            Console.WriteLine($"{x242} rows inserted");
            foreach (ArmyPerson a in apList)
                Console.WriteLine(a.Email);
            apList = apdb.SelectAll();
            //delete
            ArmyPerson arpe = apList[apList.Count() - 1];
            apdb.Delete(arpe);
            int y8 = apdb.SaveChanges();
            Console.WriteLine($"{y8} rows were deleted");

            //parent============
            ParentDB pardb = new();
            ParentList parList = pardb.SelectAll();
            //update
            Parent par = parList.First();
            par.Email += "aaa";
            pardb.Update(par);
            int x49 = pardb.SaveChanges();
            Console.WriteLine($"{x49} rows were updated");
            //insert
            Parent myParent = new Parent()
            {
                PersonID = "45000000000",
                PrivateName = "דני",
                FamilyName = "כהן",
                Email = "dani2225552@gmail.com",
                PhoneNumber = "0505567667",
                BirthDate = new DateTime(2005, 5, 10),
                LivingCity = myCity,
                StreetNumber = "הרצל 10",
                Pass = "1234"
            };
            pardb.Insert(myParent);
            int x72 = pardb.SaveChanges();

            Console.WriteLine($"{x72} rows inserted");

            foreach (Parent p in parList)
                Console.WriteLine(p.Email);
            parList = pardb.SelectAll();
            //delete
            Parent pare = parList[parList.Count() - 1];
            pardb.Delete(pare);
            int y9 = pardb.SaveChanges();
            Console.WriteLine($"{y9} rows were deleted");

            // GradesForArmyTasks===============
            GradesForArmyTasksDB gdb = new();
            GradesForArmyTasksList gList = gdb.SelectAll();
            //update
            GradesForArmyTasks g = gList.First();
            g.Grade += 1;

            gdb.Update(g);
            int x4 = gdb.SaveChanges();
            Console.WriteLine($"{x4} rows were updated");
            //insert
            GradesForArmyTasks myGrade = new GradesForArmyTasks()
            {
                ArmyTasksType = atList.First(),
                Grade = 90,
                MalshabID = myMalshab
            };
            gdb.Insert(myGrade);
            int x82 = gdb.SaveChanges();

            Console.WriteLine($"{x82} rows inserted");
            foreach (GradesForArmyTasks grade in gList)
                Console.WriteLine(grade.Grade);
            gList = gdb.SelectAll();
            //delete
            GradesForArmyTasks gfata = gList[gList.Count() - 1];
            gdb.Delete(gfata);
            int y10 = gdb.SaveChanges();
            Console.WriteLine($"{y10} rows were deleted");

            //// ParentForMalshab=========
            //ParentForMalshabDB pfmdb = new();
            //ParentForMalshabList pfmList = pfmdb.SelectAll();
            ////update
            //GradesForArmyTasks g = gList[0];
            //g.Grade += 1;

            //gdb.Update(g);
            //int x422 = gdb.SaveChanges();
            //Console.WriteLine($"{x422} rows were updated");
            ////insert
            //ParentForMalshab myParentForMalshab = new ParentForMalshab()
            //{
            //    Malshab = myMalshab,
            //    Parent = myParent
            //};
            //cdb.Insert(myParentForMalshab);

            //foreach (ParentForMalshab p in pfmList)
            //    Console.WriteLine(p.Parent);


            // RecordsForMalshab================
            RecordsForMalshabDB rdb = new();
            RecordsForMalshabList rList = rdb.SelectAll();
            //update
            RecordsForMalshab r = rList.First();
            r.RecordType.Description += "1";

            rdb.Update(r);
            int x6 = rdb.SaveChanges();
            Console.WriteLine($"{x6} rows were updated");
            //insert
            RecordsForMalshab myRecord = new RecordsForMalshab()
            {
                GettingDate = new DateTime(2026, 11, 30),
                RecordType = rtList.First(),
                MalshabID = mList.First()
            };
            rdb.Insert(myRecord);
            int x111 = rdb.SaveChanges();

            Console.WriteLine($"{x111} rows inserted");

            foreach (RecordsForMalshab record in rList)
                Console.WriteLine(record.RecordType);

            rList = rdb.SelectAll();

            //delete
            RecordsForMalshab refma = rList[rList.Count() - 1];
            rdb.Delete(refma);
            int y11 = rdb.SaveChanges();
            Console.WriteLine($"{y11} rows were deleted");


            // SubjectsForMalshab=================
            SubjectsForMalshabDB sfmdb = new();
            SubjectsForMalshabList sfmList = sfmdb.SelectAll();
            //update
            SubjectsForMalshab sfm = sfmList[sfmList.Count()-2];
            sfm.FinalGrade += 1;

            sfmdb.Update(sfm);
            int x9 = sfmdb.SaveChanges();
            Console.WriteLine($"{x9} rows were updated");
            //insert
            SubjectsForMalshab mySubject = new SubjectsForMalshab()
            {
                SubjectsType = stList[stList.Count()-1],
                Points = 5,
                FinalGrade = 98,
                MalshabID = mList[mList.Count()-1]
            };
            sfmdb.Insert(mySubject);
            int x999 = sfmdb.SaveChanges();

            Console.WriteLine($"{x999} rows inserted");
            foreach (SubjectsForMalshab s in sfmList)
                Console.WriteLine(s.FinalGrade);
            sfmList = sfmdb.SelectAll();
            //delete
            SubjectsForMalshab sufmal = sfmList[sfmList.Count() - 1];
            sfmdb.Delete(sufmal);
            int y12 = sfmdb.SaveChanges();
            Console.WriteLine($"{y12} rows were deleted");

            //parentformalshab===========
            ParentForMalshabDB pfmdb = new();
            ParentForMalshabList pfmList = pfmdb.SelectAll();
            //update
            parList = pardb.SelectAll();

            ParentForMalshab pfm = pfmList[pfmList.Count()-1];
            pfm.Parent = parList[parList.Count()-1];
            pfmdb.Update(pfm);
            int x20202020 = pfmdb.SaveChanges();
            Console.WriteLine($"{x20202020} rows were updated");
            //insert
            mList = mdb.SelectAll();
            parList = pardb.SelectAll();
            ParentForMalshab mypfm = new ParentForMalshab()
            {
                Malshab= mList[mList.Count() - 1],
                Parent= parList[parList.Count() - 1]
            };
            pfmdb.Insert(mypfm);
            int x99900090 = pfmdb.SaveChanges();

            Console.WriteLine($"{x99900090} rows inserted");
            foreach (ParentForMalshab p in pfmList)
                Console.WriteLine(p.Malshab);
            pfmList = pfmdb.SelectAll();

            //delete
            ParentForMalshab parfma = pfmList[pfmList.Count() - 1];
            pfmdb.Delete(parfma);
            int y13 = pfmdb.SaveChanges();
            Console.WriteLine($"{y13} rows were deleted");



            //======================================================//





            //SubjectsTypeDB cdb = new();
            //SubjectsTypeList cList = cdb.SelectAll();
            //foreach (SubjectsType c in cList)
            //    Console.WriteLine(c.SubjectName);

            //PersonDB pdb = new();
            //PersonList pList = pdb.SelectAll();
            //foreach (Person p in pList)
            //    Console.WriteLine(p.PrivateName);


            //Console.WriteLine(PersonDB.SelectById(1).FamilyName);



            //ParentDB padb = new ParentDB();
            //ParentList paList = padb.SelectAll();
            //foreach (Parent parent in paList)
            //{
            //    Console.WriteLine(parent.Email);
            //}

            //Console.WriteLine(ParentDB.SelectById(1));



            //MalshabDB mdb = new MalshabDB();
            //MalshabList mList = mdb.SelectAll();
            //foreach (Malshab m in mList)
            //{
            //    Console.WriteLine(m.Id);
            //}

            //Console.WriteLine(MalshabDB.SelectById(1));



            //ArmyPersonDB adb = new ArmyPersonDB();
            //ArmyPersonList aList = adb.SelectAll();
            //foreach (ArmyPerson a in aList)
            //{
            //    Console.WriteLine(a.Email);
            //}

            //Console.WriteLine(ArmyPersonDB.SelectById(1));



            //GradesForArmyTasksDB gdb = new GradesForArmyTasksDB();
            //GradesForArmyTasksList gList = gdb.SelectAll();
            //foreach (GradesForArmyTasks g in gList)
            //{
            //    // Console.WriteLine(g.ArmyTasksType); לא נותן להדפיס כי צריך טו סטרינג
            //    Console.WriteLine(g.Grade);
            //}

            //Console.WriteLine(GradesForArmyTasksDB.SelectById(1));



            //ParentForMalshabDB pdb = new ParentForMalshabDB();
            //ParentForMalshabList pList = pdb.SelectAll();
            //foreach (ParentForMalshab p in pList)
            //{
            //    Console.WriteLine(p.Id);
            //}

            //Console.WriteLine(ParentForMalshabDB.SelectById(1));



            //RecordsForMalshabDB rdb = new RecordsForMalshabDB();
            //RecordsForMalshabList rList = rdb.SelectAll();
            //foreach (RecordsForMalshab r in rList)
            //{
            //    Console.WriteLine(r.Id);
            //}

            //Console.WriteLine(RecordsForMalshabDB.SelectById(1));




            //SubjectsForMalshabDB sdb = new SubjectsForMalshabDB();
            //SubjectsForMalshabList sList = sdb.SelectAll();
            //foreach (SubjectsForMalshab s in sList)
            //{
            //    Console.WriteLine(s.FinalGrade);
            //}

            //Console.WriteLine(SubjectsForMalshabDB.SelectById(1));




            //CitiesDB cdb = new();
            //CitiesList cList = cdb.SelectAll();
            //foreach (Cities c in cList)
            //    Console.WriteLine(c.CityName);
            //Cities cityToUpdate = cList[0];
            //cityToUpdate.CityName += "אאא";
            //cdb.Update(cityToUpdate);
            //int x = cdb.SaveChanges();
            //Console.WriteLine($"{x}rows were updated");
            //foreach (Cities c in cList)
            //    Console.WriteLine(c.CityName);

            //========================================================================


            //// שמירת כל השינויים
            //int y = cdb.SaveChanges();

            //Console.WriteLine($"{y} rows inserted");



        }
    }
}
