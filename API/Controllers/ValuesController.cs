using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using IDF_MALSHAB;
using VIEW_MODEL_IDFF;

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        // ========== Cities ==========

        [HttpGet]
        public CitiesList SelectAllCities()
        {
            CitiesDB db = new();
            return db.SelectAll();
        }

        [HttpPost]
        public int InsertCity([FromBody] Cities c)
        {
            CitiesDB db = new();
            db.Insert(c);
            return db.SaveChanges();
        }

        [HttpPut]
        public int UpdateCity([FromBody] Cities c)
        {
            CitiesDB db = new();
            db.Update(c);
            return db.SaveChanges();
        }

        [HttpDelete]
        public int DeleteCity([FromBody] Cities c)
        {
            CitiesDB db = new();
            db.Delete(c);
            return db.SaveChanges();
        }


        // ========== SubjectsType ==========

        [HttpGet]
        public SubjectsTypeList SelectAllSubjectsTypes()
        {
            SubjectsTypeDB db = new();
            return db.SelectAll();
        }

        [HttpPost]
        public int InsertSubjectsType([FromBody] SubjectsType s)
        {
            SubjectsTypeDB db = new();
            db.Insert(s);
            return db.SaveChanges();
        }

        [HttpPut]
        public int UpdateSubjectsType([FromBody] SubjectsType s)
        {
            SubjectsTypeDB db = new();
            db.Update(s);
            return db.SaveChanges();
        }

        [HttpDelete]
        public int DeleteSubjectsType([FromBody] SubjectsType s)
        {
            SubjectsTypeDB db = new();
            db.Delete(s);
            return db.SaveChanges();
        }


        // ========== RecordsType ==========

        [HttpGet]
        public RecordsTypeList SelectAllRecordsTypes()
        {
            RecordsTypeDB db = new();
            return db.SelectAll();
        }

        [HttpPost]
        public int InsertRecordsType([FromBody] RecordsType r)
        {
            RecordsTypeDB db = new();
            db.Insert(r);
            return db.SaveChanges();
        }

        [HttpPut]
        public int UpdateRecordsType([FromBody] RecordsType r)
        {
            RecordsTypeDB db = new();
            db.Update(r);
            return db.SaveChanges();
        }

        [HttpDelete]
        public int DeleteRecordsType([FromBody] RecordsType r)
        {
            RecordsTypeDB db = new();
            db.Delete(r);
            return db.SaveChanges();
        }


        // ========== StatusType ==========

        [HttpGet]
        public StatusTypeList SelectAllStatusTypes()
        {
            StatusTypeDB db = new();
            return db.SelectAll();
        }

        [HttpPost]
        public int InsertStatusType([FromBody] StatusType s)
        {
            StatusTypeDB db = new();
            db.Insert(s);
            return db.SaveChanges();
        }

        [HttpPut]
        public int UpdateStatusType([FromBody] StatusType s)
        {
            StatusTypeDB db = new();
            db.Update(s);
            return db.SaveChanges();
        }

        [HttpDelete]
        public int DeleteStatusType([FromBody] StatusType s)
        {
            StatusTypeDB db = new();
            db.Delete(s);
            return db.SaveChanges();
        }


        // ========== ArmyTasksType ==========

        [HttpGet]
        public ArmyTasksTypeList SelectAllArmyTasksTypes()
        {
            ArmyTasksTypeDB db = new();
            return db.SelectAll();
        }

        [HttpPost]
        public int InsertArmyTasksType([FromBody] ArmyTasksType a)
        {
            ArmyTasksTypeDB db = new();
            db.Insert(a);
            return db.SaveChanges();
        }

        [HttpPut]
        public int UpdateArmyTasksType([FromBody] ArmyTasksType a)
        {
            ArmyTasksTypeDB db = new();
            db.Update(a);
            return db.SaveChanges();
        }

        [HttpDelete]
        public int DeleteArmyTasksType([FromBody] ArmyTasksType a)
        {
            ArmyTasksTypeDB db = new();
            db.Delete(a);
            return db.SaveChanges();
        }


        // ========== Person ==========

        [HttpGet]
        public PersonList SelectAllPersons()
        {
            PersonDB db = new();
            return db.SelectAll();
        }

        [HttpPost]
        public int InsertPerson([FromBody] Person p)
        {
            PersonDB db = new();
            db.Insert(p);
            return db.SaveChanges();
        }

        [HttpPut]
        public int UpdatePerson([FromBody] Person p)
        {
            PersonDB db = new();
            db.Update(p);
            return db.SaveChanges();
        }

        [HttpDelete]
        public int DeletePerson([FromBody] Person p)
        {
            PersonDB db = new();
            db.Delete(p);
            return db.SaveChanges();
        }


        // ========== Malshab ==========

        [HttpGet]
        public MalshabList SelectAllMalshab()
        {
            MalshabDB db = new();
            return db.SelectAll();
        }

        [HttpPost]
        public int InsertMalshab([FromBody] Malshab m)
        {
            MalshabDB db = new();
            db.Insert(m);
            return db.SaveChanges();
        }

        [HttpPut]
        public int UpdateMalshab([FromBody] Malshab m)
        {
            MalshabDB db = new();
            db.Update(m);
            return db.SaveChanges();
        }

        [HttpDelete]
        public int DeleteMalshab([FromBody] Malshab m)
        {
            MalshabDB db = new();
            db.Delete(m);
            return db.SaveChanges();
        }


        // ========== ArmyPerson ==========

        [HttpGet]
        public ArmyPersonList SelectAllArmyPersons()
        {
            ArmyPersonDB db = new();
            return db.SelectAll();
        }

        [HttpPost]
        public int InsertArmyPerson([FromBody] ArmyPerson a)
        {
            ArmyPersonDB db = new();
            db.Insert(a);
            return db.SaveChanges();
        }

        [HttpPut]
        public int UpdateArmyPerson([FromBody] ArmyPerson a)
        {
            ArmyPersonDB db = new();
            db.Update(a);
            return db.SaveChanges();
        }

        [HttpDelete]
        public int DeleteArmyPerson([FromBody] ArmyPerson a)
        {
            ArmyPersonDB db = new();
            db.Delete(a);
            return db.SaveChanges();
        }


        // ========== Parent ==========

        [HttpGet]
        public ParentList SelectAllParents()
        {
            ParentDB db = new();
            return db.SelectAll();
        }

        [HttpPost]
        public int InsertParent([FromBody] Parent p)
        {
            ParentDB db = new();
            db.Insert(p);
            return db.SaveChanges();
        }

        [HttpPut]
        public int UpdateParent([FromBody] Parent p)
        {
            ParentDB db = new();
            db.Update(p);
            return db.SaveChanges();
        }

        [HttpDelete]
        public int DeleteParent([FromBody] Parent p)
        {
            ParentDB db = new();
            db.Delete(p);
            return db.SaveChanges();
        }


        // ========== GradesForArmyTasks ==========

        [HttpGet]
        public GradesForArmyTasksList SelectAllGradesForArmyTasks()
        {
            GradesForArmyTasksDB db = new();
            return db.SelectAll();
        }

        [HttpPost]
        public int InsertGradeForArmyTask([FromBody] GradesForArmyTasks g)
        {
            GradesForArmyTasksDB db = new();
            db.Insert(g);
            return db.SaveChanges();
        }

        [HttpPut]
        public int UpdateGradeForArmyTask([FromBody] GradesForArmyTasks g)
        {
            GradesForArmyTasksDB db = new();
            db.Update(g);
            return db.SaveChanges();
        }

        [HttpDelete]
        public int DeleteGradeForArmyTask([FromBody] GradesForArmyTasks g)
        {
            GradesForArmyTasksDB db = new();
            db.Delete(g);
            return db.SaveChanges();
        }


        // ========== RecordsForMalshab ==========

        [HttpGet]
        public RecordsForMalshabList SelectAllRecordsForMalshab()
        {
            RecordsForMalshabDB db = new();
            return db.SelectAll();
        }

        [HttpPost]
        public int InsertRecordForMalshab([FromBody] RecordsForMalshab r)
        {
            RecordsForMalshabDB db = new();
            db.Insert(r);
            return db.SaveChanges();
        }

        [HttpPut]
        public int UpdateRecordForMalshab([FromBody] RecordsForMalshab r)
        {
            RecordsForMalshabDB db = new();
            db.Update(r);
            return db.SaveChanges();
        }

        [HttpDelete]
        public int DeleteRecordForMalshab([FromBody] RecordsForMalshab r)
        {
            RecordsForMalshabDB db = new();
            db.Delete(r);
            return db.SaveChanges();
        }


        // ========== SubjectsForMalshab ==========

        [HttpGet]
        public SubjectsForMalshabList SelectAllSubjectsForMalshab()
        {
            SubjectsForMalshabDB db = new();
            return db.SelectAll();
        }

        [HttpPost]
        public int InsertSubjectForMalshab([FromBody] SubjectsForMalshab s)
        {
            SubjectsForMalshabDB db = new();
            db.Insert(s);
            return db.SaveChanges();
        }

        [HttpPut]
        public int UpdateSubjectForMalshab([FromBody] SubjectsForMalshab s)
        {
            SubjectsForMalshabDB db = new();
            db.Update(s);
            return db.SaveChanges();
        }

        [HttpDelete]
        public int DeleteSubjectForMalshab([FromBody] SubjectsForMalshab s)
        {
            SubjectsForMalshabDB db = new();
            db.Delete(s);
            return db.SaveChanges();
        }


        // ========== ParentForMalshab ==========

        [HttpGet]
        public ParentForMalshabList SelectAllParentsForMalshab()
        {
            ParentForMalshabDB db = new();
            return db.SelectAll();
        }

        [HttpPost]
        public int InsertParentForMalshab([FromBody] ParentForMalshab p)
        {
            ParentForMalshabDB db = new();
            db.Insert(p);
            return db.SaveChanges();
        }

        [HttpPut]
        public int UpdateParentForMalshab([FromBody] ParentForMalshab p)
        {
            ParentForMalshabDB db = new();
            db.Update(p);
            return db.SaveChanges();
        }

        [HttpDelete]
        public int DeleteParentForMalshab([FromBody] ParentForMalshab p)
        {
            ParentForMalshabDB db = new();
            db.Delete(p);
            return db.SaveChanges();
        }
    }
}
