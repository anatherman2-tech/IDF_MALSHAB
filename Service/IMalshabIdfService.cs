using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IDF_MALSHAB;

namespace Service
{
    public interface IMalshabIdfService
    {

        //cities========================
        public Task<CitiesList> GetAllCities();
        public Task<int> DeleteOneCities(int id);
        public Task<int> UpdateOneCities(Cities city);
        public Task<int> InsertOneCities(Cities city);


        //SubjectsType========================
        public Task<SubjectsTypeList> GetAllSubjectsTypes();
        public Task<int> DeleteOneSubjectsType(int id);
        public Task<int> UpdateOneSubjectsType(SubjectsType subjectType);
        public Task<int> InsertOneSubjectsType(SubjectsType subjectType);


        //RecordsType========================
        public Task<RecordsTypeList> GetAllRecordsTypes();
        public Task<int> DeleteOneRecordsType(int id);
        public Task<int> UpdateOneRecordsType(RecordsType recordType);
        public Task<int> InsertOneRecordsType(RecordsType recordType);


        //StatusType========================
        public Task<StatusTypeList> GetAllStatusTypes();
        public Task<int> DeleteOneStatusType(int id);
        public Task<int> UpdateOneStatusType(StatusType statusType);
        public Task<int> InsertOneStatusType(StatusType statusType);


        //ArmyTasksType========================
        public Task<ArmyTasksTypeList> GetAllArmyTasksTypes();
        public Task<int> DeleteOneArmyTasksType(int id);
        public Task<int> UpdateOneArmyTasksType(ArmyTasksType armyTasksType);
        public Task<int> InsertOneArmyTasksType(ArmyTasksType armyTasksType);


        //Person========================
        public Task<PersonList> GetAllPersons();
        public Task<int> DeleteOnePerson(int id);
        public Task<int> UpdateOnePerson(Person person);
        public Task<int> InsertOnePerson(Person person);


        //Malshab========================
        public Task<MalshabList> GetAllMalshab();
        public Task<int> DeleteOneMalshab(int id);
        public Task<int> UpdateOneMalshab(Malshab malshab);
        public Task<int> InsertOneMalshab(Malshab malshab);


        //ArmyPerson========================
        public Task<ArmyPersonList> GetAllArmyPersons();
        public Task<int> DeleteOneArmyPerson(int id);
        public Task<int> UpdateOneArmyPerson(ArmyPerson armyPerson);
        public Task<int> InsertOneArmyPerson(ArmyPerson armyPerson);


        //Parent========================
        public Task<ParentList> GetAllParents();
        public Task<int> DeleteOneParent(int id);
        public Task<int> UpdateOneParent(Parent parent);
        public Task<int> InsertOneParent(Parent parent);


        //GradesForArmyTasks========================
        public Task<GradesForArmyTasksList> GetAllGradesForArmyTasks();
        public Task<int> DeleteOneGradesForArmyTasks(int id);
        public Task<int> UpdateOneGradesForArmyTasks(GradesForArmyTasks grade);
        public Task<int> InsertOneGradesForArmyTasks(GradesForArmyTasks grade);


        //RecordsForMalshab========================
        public Task<RecordsForMalshabList> GetAllRecordsForMalshab();
        public Task<int> DeleteOneRecordsForMalshab(int id);
        public Task<int> UpdateOneRecordsForMalshab(RecordsForMalshab record);
        public Task<int> InsertOneRecordsForMalshab(RecordsForMalshab record);


        //SubjectsForMalshab========================
        public Task<SubjectsForMalshabList> GetAllSubjectsForMalshab();
        public Task<int> DeleteOneSubjectsForMalshab(int id);
        public Task<int> UpdateOneSubjectsForMalshab(SubjectsForMalshab subject);
        public Task<int> InsertOneSubjectsForMalshab(SubjectsForMalshab subject);


        //ParentForMalshab========================
        public Task<ParentForMalshabList> GetAllParentsForMalshab();
        public Task<int> DeleteOneParentForMalshab(int id);
        public Task<int> UpdateOneParentForMalshab(ParentForMalshab parentForMalshab);
        public Task<int> InsertOneParentForMalshab(ParentForMalshab parentForMalshab);


    }
}
