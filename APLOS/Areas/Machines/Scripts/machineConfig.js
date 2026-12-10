MachineConfig.$inject = ['$routeProvider', '$locationProvider'];
function MachineConfig($routeProvider, $locationProvider) {
    $routeProvider
        .when('/machine-class', {
            templateUrl: 'Machines/machineclass',
            controller: 'machineClassController'
        })
        .when('/operation', {
            templateUrl: 'Machines/operation',
            controller: 'operationController'
        })
        .when('/operation-type', {
            templateUrl: 'Machines/operationtype',
            controller: 'operationTypeController'
        })
        .when('/operation-variation', {
            templateUrl: 'Machines/operationVariation',
            controller: 'operationVariationController'
        })
        .when('/third-party-operation', {
            templateUrl: 'Machines/thirdpartyoperation',
            controller: 'thirdPartyOperationController'
        })
        .when('/operation-category', {
            templateUrl: 'Machines/operationcategory',
            controller: 'operationCategoryController'
        })
        .when('/operation-activity', {
            templateUrl: 'Machines/operationActivity',
            controller: 'operationActivityController'
        })
        .when('/entity-operation-settings', {
            templateUrl: 'Machines/entityOperationSettings',
            controller: 'entityOperationSettingsController'
        })
        .when('/machine-variant', {
            templateUrl: 'Machines/MachineVariant',
            controller: 'machineVariantController'
        })
        .when('/operation-motion', {
            templateUrl: 'Machines/operationMotion',
            controller: 'operationMotionController'
        })
        .when('/stitch-code', {
            templateUrl: 'Machines/stitchCode',
            controller: 'stitchCodeController'
        })
        .when('/production-system', {
            templateUrl: 'Machines/productionSystem',
            controller: 'productionSystemController'
        })
        .when('/machine-attribute', {
            templateUrl: 'Machines/MachineAttribute',
            controller: 'machineAttributeController'
        })
        .when('/machine-category', {
            templateUrl: 'machines/machinecategory/aplos',
            controller: 'machineCategoryController'
        })
        .when('/machine-subcategory', {
            templateUrl: 'machines/machinesubcategory/aplos',
            controller: 'machineSubCategoryController'
        })

        //.when('/machine-master', {
        //    templateUrl: 'Machines/MachineMaster/aplos',
        //    controller: 'machineMasterController'
        //})

        .when('/machine-maintenance-scheduling', {
            templateUrl: 'Machines/MaintenanceScheduling/Aplos',
            controller: 'maintenanceSchedulingController'
        })

        .when('/maintenance-status-details', {
            templateUrl: 'Machines/MaintenanceStatusDetails/Aplos',
            controller: 'maintenanceStatusDetailsController'
        })

        .when('/pending-maintenance-schedule', {
            templateUrl: 'Machines/PendingMaintenanceSchedule/Aplos',
            controller: 'pendingMaintenanceScheduleController'
        })

        .when('/skill-management', {
            templateUrl: 'Machines/SkillManagement/Aplos',
            controller: 'skillManagementController'
        })

        .when('/skill-management-details', {
            templateUrl: 'Machines/SkillManagementDetails/Aplos',
            controller: 'skillManagementDetailsController'
        })

        .when('/pending-skill-management', {
            templateUrl: 'Machines/PendingSkillManagement/Aplos',
            controller: 'pendingSkillManagementController'
        })

        .when('/position-wise-designation', {
            templateUrl: 'Machines/PositionWiseDesignation/Aplos',
            controller: 'positionWiseDesignationController'
        })

        .when('/special-issue-control', {
            templateUrl: 'Machines/SpecialIssueControl/Aplos',
            controller: 'specialIssueControlController'
        })

        .when('/issue-control-update', {
            templateUrl: 'Machines/SpecialIssueControlUpdate/Aplos',
            controller: 'specialIssueControlUpdateController'
        })

        .when('/issue-control-register', {
            templateUrl: 'Machines/SpecialIssueControlRegister/Aplos',
            controller: 'specialIssueControlRegisterController'
        })

        .when('/special-issue-report', {
            templateUrl: 'Machines/SpecialIssueControlReport/Aplos',
            controller: 'specialIssueControlReportController'
        })

        .when('/incedent-category', {
            templateUrl: 'Machines/IncedentCategory/Aplos',
            controller: 'incedentCategoryController'
        })

        .when('/incedent-creation', {
            templateUrl: 'Machines/IncedentCategoryUpdate/Aplos',
            controller: 'incedentCategoryUpdateController'
        })

        .when('/incedent-update', {
            templateUrl: 'Machines/IncedentUpdate/Aplos',
            controller: 'incedentUpdateController'
        })

        .when('/maintenance-summary-report', {
            templateUrl: 'Machines/MaintenanceSummaryReport/Aplos',
            controller: 'maintenanceSummaryReportController'
        })

        .when('/maintenance-planning-report', {
            templateUrl: 'Machines/MaintenancePlanningReport/Aplos',
            controller: 'maintenancePlanningReportController'
        })

        .when('/team-definition', {
            templateUrl: 'Machines/TeamDefinition/Aplos',
            controller: 'teamDefinitionController'
        })

        .when('/team-plan-report', {
            templateUrl: 'Machines/TeamPlanReport/Aplos',
            controller: 'teamPlanReportController'
        })

        .when('/machine-masters', {
            templateUrl: 'Machines/MachineMas/aplos',
            controller: 'machineMasterControllers'
        })
        .when('/machine-equipment-helpdesk', {
            templateUrl: 'Machines/MachineandEquipmentHelpDesk/aplos',
            controller: 'MachineandEquipmentHelpDeskController'
        })
        .when('/tool-master', {
            templateUrl: 'Machines/MachineandEquipmentHelpDesk/ToolMasterSetup',
            controller: 'ToolMasterController'
        })
        .when('/spare-consumable-item', {
            templateUrl: 'Machines/SpareAndConsumableItemManagement/Aplos',
            controller: 'SpareAndConsumableItemManagementController'
        })
        .when('/spare-consumable-transation', {
            templateUrl: 'Machines/SpareAndConsumableItemManagement/Transation',
            controller: 'SpareAndConsumableTransationController'
        })
        ;


   
       

    
}


